namespace SistemaBanco.Models;

public class ContaBancaria
{
    // 1. PROPRIEDADES PÚBLICAS (o que outras classes podem consultar na conta)
    public int Numero { get; }                   // só leitura: definido uma única vez na criação
    public string Titular { get; }               // só leitura: nome do dono da conta
    public decimal Saldo { get; private set; }   // todos podem ler, mas só a própria classe altera

    // 2. CAMPOS PRIVADOS (dados internos protegidos — ninguém fora da classe acessa)
    private string _senha;                       // senha guardada de forma segura
    private List<Transacao> _extrato = [];       // histórico de todas as movimentações da conta

    // 3. CONSTRUTOR (executa automaticamente quando fazemos 'new ContaBancaria(...)')
    public ContaBancaria(int numero, string titular, string senha, decimal saldoInicial = 0m)
    {
        Numero = numero;
        Titular = titular;
        _senha = senha;
        Saldo = saldoInicial;

        // Já registra a abertura como primeira linha do extrato
        _extrato.Add(new Transacao("Abertura da conta", saldoInicial, "Saldo inicial"));
    }

    // 4. AUTENTICAÇÃO: compara a senha digitada no login com a senha privada da conta
    public bool ValidarSenha(string senha)
    {
        return _senha == senha;
    }

    // 5. DEPÓSITO: soma o valor no saldo e registra uma nova Transacao no extrato
    public void Depositar(decimal valor, string descricao = "Depósito")
    {
        Saldo += valor;
        _extrato.Add(new Transacao("Depósito", valor, descricao));
    }

    // 6. SAQUE: verifica se há saldo suficiente; se houver, desconta, registra e retorna true
    public bool Sacar(decimal valor, string descricao = "Saque")
    {
        if (Saldo >= valor)
        {
            Saldo -= valor;
            _extrato.Add(new Transacao("Saque", valor, descricao));
            return true;
        }
        return false; // saldo insuficiente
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
}
