using System.Security.Cryptography;
using System.Text;

namespace SistemaBanco.Models;

public class ContaBancaria
{
    // 1. PROPRIEDADES PÚBLICAS (o que outras classes podem consultar na conta)
    public int Numero { get; }                   // só leitura: definido uma única vez na criação
    public string Titular { get; }               // só leitura: nome do dono da conta
    public decimal Saldo { get; private set; }   // todos podem ler, mas só a própria classe altera

    // 2. CAMPOS PRIVADOS (dados internos protegidos — ninguém fora da classe acessa)
    private string _senhaHash;                   // armazena o hash SHA-256 da senha (nunca em texto puro)
    private List<Transacao> _extrato = [];       // histórico de todas as movimentações da conta

    // 3. CONSTRUTOR (executa automaticamente quando fazemos 'new ContaBancaria(...)')
    public ContaBancaria(int numero, string titular, string senha, decimal saldoInicial = 0m)
    {
        if (saldoInicial < 0)
            throw new ArgumentException("Saldo inicial não pode ser negativo.");

        Numero = numero;
        Titular = titular;
        _senhaHash = GerarHash(senha);
        Saldo = saldoInicial;

        // Já registra a abertura como primeira linha do extrato
        _extrato.Add(new Transacao("Abertura da conta", saldoInicial, "Saldo inicial"));
    }

    // 4. AUTENTICAÇÃO: gera o hash da senha digitada e compara com o hash salvo
    public bool ValidarSenha(string senha)
    {
        return _senhaHash == GerarHash(senha);
    }

    // 5. DEPÓSITO: valida valor positivo, soma no saldo e registra uma nova Transacao no extrato
    public bool Depositar(decimal valor, string descricao = "Depósito")
    {
        if (valor <= 0) return false;

        Saldo += valor;
        _extrato.Add(new Transacao("Depósito", valor, descricao));
        return true;
    }

    // 6. SAQUE: valida valor positivo e saldo suficiente; se válido, desconta, registra e retorna true
    public bool Sacar(decimal valor, string descricao = "Saque")
    {
        if (valor <= 0 || valor > Saldo) return false;

        Saldo -= valor;
        _extrato.Add(new Transacao("Saque", valor, descricao));
        return true;
    }

    // 7. TRANSFERÊNCIA: reaproveita Sacar (nesta conta) e Depositar (na conta destino)
    public bool Transferir(decimal valor, ContaBancaria destino)
    {
        if (Sacar(valor, $"Para {destino.Titular} #{destino.Numero}"))
        {
            destino.Depositar(valor, $"De {Titular} #{Numero}");
            return true;
        }
        return false;
    }

    // 8. EXTRATO: percorre cada objeto Transacao da lista e imprime já formatado
    public void ExibirExtrato()
    {
        Console.WriteLine($"\n=== EXTRATO DA CONTA #{Numero} ({Titular}) ===");
        foreach (Transacao t in _extrato)
        {
            Console.WriteLine(t.Formatar());
        }
        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"Saldo atual: {Saldo:C}");
    }

    // Gera hash SHA-256 em hexadecimal para não guardar a senha em texto puro
    private static string GerarHash(string texto)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(texto));
        return Convert.ToHexString(bytes);
    }
}
