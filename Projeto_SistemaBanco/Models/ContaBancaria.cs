using System.Security.Cryptography;

namespace SistemaBanco.Models;

public class ContaBancaria
{
    // 1. PROPRIEDADES PÚBLICAS (o que outras classes podem consultar na conta)
    public int Numero { get; }                   // só leitura: definido uma única vez na criação
    public string Titular { get; }               // só leitura: nome do dono da conta
    public decimal Saldo { get; private set; }   // todos podem ler, mas só a própria classe altera

    // 2. CAMPOS PRIVADOS (dados internos protegidos — ninguém fora da classe acessa)
    private readonly byte[] _senhaSalt;          // salt aleatório único por conta
    private readonly byte[] _senhaHash;          // hash derivado com PBKDF2-SHA256
    private List<Transacao> _extrato = [];       // histórico de todas as movimentações da conta

    // 3. CONSTRUTOR (executa automaticamente quando fazemos 'new ContaBancaria(...)')
    public ContaBancaria(int numero, string titular, string senha, decimal saldoInicial = 0m)
    {
        if (saldoInicial < 0)
            throw new ArgumentException("Saldo inicial não pode ser negativo.");

        Numero = numero;
        Titular = titular;
        _senhaSalt = RandomNumberGenerator.GetBytes(16);
        _senhaHash = DerivarHash(senha, _senhaSalt);
        Saldo = saldoInicial;

        // Já registra a abertura como primeira linha do extrato
        _extrato.Add(new Transacao("Abertura da conta", saldoInicial, "Saldo inicial"));
    }

    // 4. AUTENTICAÇÃO: deriva o hash da senha digitada com o mesmo salt e compara em tempo constante
    public bool ValidarSenha(string senha)
    {
        byte[] hashDigitado = DerivarHash(senha, _senhaSalt);
        return CryptographicOperations.FixedTimeEquals(_senhaHash, hashDigitado);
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

    // 7. TRANSFERÊNCIA: valida valor, destino e saldo, e registra como transferência nos dois extratos
    public bool Transferir(decimal valor, ContaBancaria destino)
    {
        if (valor <= 0 || valor > Saldo || destino == this) return false;

        Saldo -= valor;
        _extrato.Add(new Transacao("Transferência enviada", valor, $"Para {destino.Titular} #{destino.Numero}"));

        destino.Saldo += valor;
        destino._extrato.Add(new Transacao("Transferência recebida", valor, $"De {Titular} #{Numero}"));
        return true;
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

    // Deriva o hash da senha com PBKDF2-SHA256 (100 mil iterações) + salt aleatório
    private static byte[] DerivarHash(string senha, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            senha,
            salt,
            iterations: 100_000,
            HashAlgorithmName.SHA256,
            outputLength: 32);
    }
}
