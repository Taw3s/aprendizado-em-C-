string titular = "Matheus";
decimal saldo = 100m;

while (true)
{
    Console.WriteLine($"\n=== BANCO DO {titular.ToUpper()} ===");
    Console.WriteLine("1 - Ver saldo");
    Console.WriteLine("2 - Depositar");
    Console.WriteLine("3 - Sacar");
    Console.WriteLine("4 - Sair");
    Console.Write("Escolha uma opção: ");

    if (!int.TryParse(Console.ReadLine(), out int opcao))
    {
        Console.WriteLine("Opção inválida!");
        continue;
    }

    if (opcao == 4)
    {
        Console.WriteLine("Até logo!");
        break;
    }

    switch (opcao)
    {
        case 1:
            Console.WriteLine($"Saldo atual: {saldo:C}");
            break;

        case 2:
            decimal deposito = LerValor("Quanto deseja depositar? ");
            saldo += deposito;
            Console.WriteLine($"Depósito realizado! Novo saldo: {saldo:C}");
            break;

        case 3:
            decimal saque = LerValor("Quanto deseja sacar? ");
            if (saque > saldo)
            {
                Console.WriteLine("Saldo insuficiente!");
            }
            else
            {
                saldo -= saque;
                Console.WriteLine($"Saque realizado! Novo saldo: {saldo:C}");
            }
            break;

        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
}

decimal LerValor(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        if (decimal.TryParse(Console.ReadLine(), out decimal valor) && valor > 0)
        {
            return valor;
        }
        Console.WriteLine("Digite um valor positivo válido!");
    }
}
