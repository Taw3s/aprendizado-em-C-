ContaBancaria conta = new ContaBancaria("Matheus", 100m);
ContaBancaria contaAna = new ContaBancaria("Ana" , 50m);
while (true)
{
    Console.WriteLine($"\n=== BANCO DO {conta.Titular.ToUpper()} ===");
    Console.WriteLine("1 - Ver saldo");
    Console.WriteLine("2 - Depositar");
    Console.WriteLine("3 - Sacar");
    Console.WriteLine("4 - Sair");
    Console.WriteLine("5 - Transferir para Ana");
    Console.Write("Escolha uma opção: ");

    if (!int.TryParse(Console.ReadLine(), out int opcao))
    {
        Console.WriteLine("Opção inválida!");
        continue;
    }

    if (opcao == 6)
    {
        Console.WriteLine("Até logo!");
        break;
    }

    switch (opcao)
    {
        case 1:
            Console.WriteLine($"Saldo atual: {conta.Saldo:C}");
            break;

        case 2:
            decimal deposito = LerValor("Quanto deseja depositar? ");
            conta.Depositar(deposito);
            Console.WriteLine($"Depósito realizado! Novo saldo: {conta.Saldo:C}");
            break;

        case 3:
            decimal saque = LerValor("Quanto deseja sacar? ");
            if (conta.Sacar(saque))
            {
                Console.WriteLine($"Saque realizado! Novo saldo: {conta.Saldo:C}");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente!");
            }
            break;

        case 4:
            conta.ExibirExtrato();
            break;
        
        case 5:
            decimal transferencia = LerValor("Quanto deseja transferir para Ana? ");
            if (conta.Transferir(transferencia, contaAna))
            {
                Console.WriteLine($"Transferência realizada! Novo saldo: {conta.Saldo:C}");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente!");
            }
            break;     
            Console.WriteLine($"Transferência realizada! Seu saldo: {conta.Saldo:C} | Saldo da {contaAna.Titular}: {contaAna.Saldo:C}");  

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
