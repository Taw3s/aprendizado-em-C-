public class ContaBancaria
{
    // 1. PROPRIEDADES (os dados — lembra uma struct em C!)
    public string Titular { get; } //so leitura
    public decimal Saldo { get; private set; } // qualquer um lê (get), só a classe altera (private set)!

    // 2. CONSTRUTOR (roda quando você dá 'new' — igual ao __init__ do Python!)
    public ContaBancaria(string titular, decimal saldoInicial)
    {   
        _extrato.Add($"Conta aberta com saldo: {saldoInicial:C}");
        Titular = titular;
        Saldo = saldoInicial;

    }

    // 3. MÉTODOS (as ações/regras da conta)
    public void Depositar(decimal valor)
    {
        _extrato.Add($"Depósito: +{valor:C}");
        Saldo += valor;
    }

    public bool Sacar(decimal valor)
    {
        if (valor > Saldo) return false;
        _extrato.Add($"Saque: -{valor:C}");
        Saldo -= valor;
        return true;
    }

    private List<string> _extrato = [];

    public void ExibirExtrato()
    {
        Console.WriteLine($"=== EXTRATO DE {Titular} ===");
        foreach (string i in _extrato)
        {
            Console.WriteLine($"Extrato: {i}");
            
        }
        Console.WriteLine($"Saldo atual: {Saldo:C}");
        }

    public bool Transferir(decimal valor, ContaBancaria destino)
    {
        if(!Sacar(valor)) return false;

        destino.Depositar(valor);

    return true;      
    }


}