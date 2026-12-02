public class ContaBancaria
{
    // 1. PROPRIEDADES (os dados — lembra uma struct em C!)
    public string Titular { get; }
    public decimal Saldo { get; private set; } // qualquer um lê (get), só a classe altera (private set)!

    // 2. CONSTRUTOR (roda quando você dá 'new' — igual ao __init__ do Python!)
    public ContaBancaria(string titular, decimal saldoInicial)
    {
        Titular = titular;
        Saldo = saldoInicial;
    }

    // 3. MÉTODOS (as ações/regras da conta)
    public void Depositar(decimal valor)
    {
        Saldo += valor;
    }

    public bool Sacar(decimal valor)
    {
        if (valor > Saldo) return false;
        Saldo -= valor;
        return true;
    }
}