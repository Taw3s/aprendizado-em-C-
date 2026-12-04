using SistemaBanco.Models;
using SistemaBanco.Services;
using SistemaBanco.Utils;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine(@"
        ██
     ████████
   ██   ██   ██
   ██   ██
    ██████
        ██   ██
   ██   ██   ██
     ████████
        ██
");
Console.ResetColor();

Console.WriteLine("=== SISTEMA BANCÁRIO ===");

BancoService banco = new BancoService();

while (true)
{
    Console.WriteLine("\n=== OPÇÕES DO BANCO ===");
    Console.WriteLine("1. Criar Conta");
    Console.WriteLine("2. Login");
    Console.WriteLine("3. Listar Todas as Contas");
    Console.WriteLine("4. Sair");

    int opcao = EntradaHelper.LerInteiro("Escolha uma opção: ", 1, 4);

    switch (opcao)
    {
        case 1:
        {
            string titular = EntradaHelper.LerTextoObrigatorio("Nome do titular: ");
            string senha = EntradaHelper.LerSenha("Crie uma senha (mín. 4 caracteres): ");
            decimal saldoInicial = EntradaHelper.LerDecimalPositivo("Saldo inicial: ", true);

            ContaBancaria nova = banco.CriarConta(titular, senha, saldoInicial);
            Console.WriteLine($"Conta criada com sucesso! Número da conta: #{nova.Numero}");
            break;
        }

        case 2:
        {
            int numero = EntradaHelper.LerInteiro("Número da conta: ");
            string senha = EntradaHelper.LerSenha("Senha: ");

            ContaBancaria? contaLogada = banco.Login(numero, senha); // Confirme se é Login ou login no seu Service
            if (contaLogada == null)
            {
                Console.WriteLine("Conta ou senha inválida!");
            }
            else
            {
                MenuDaConta(contaLogada, banco);
            }
            break;
        }

        case 3:
            banco.ListarContas();
            break;

        case 4:
            Console.WriteLine("Até Logo!");
            return;
    }
}

void MenuDaConta(ContaBancaria conta, BancoService banco)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine($"Bem-vindo(a), {conta.Titular}!");
        Console.WriteLine("=== MENU DA CONTA ===");
        Console.WriteLine("1. Depositar");
        Console.WriteLine("2. Sacar");
        Console.WriteLine("3. Verificar Saldo");
        Console.WriteLine("4. Transferir");
        Console.WriteLine("5. Extrato");
        Console.WriteLine("6. Deslogar");

        int opcao = EntradaHelper.LerInteiro("Escolha uma opção: ", 1, 6);

        switch (opcao)
        {
            case 1:
                Console.WriteLine("=== DEPÓSITO ===");
                decimal valorDeposito = EntradaHelper.LerDecimalPositivo("Valor do depósito: ");
                conta.Depositar(valorDeposito);
                Console.WriteLine("Depósito realizado com sucesso!");
                break;

            case 2:
                Console.WriteLine("=== SAQUE ===");
                decimal valorSaque = EntradaHelper.LerDecimalPositivo("Valor do saque: ");
                if (conta.Sacar(valorSaque))
                {
                    Console.WriteLine("Saque realizado com sucesso!");
                }
                else
                {
                    Console.WriteLine("Saldo insuficiente!");
                }
                break;

            case 3:
                Console.WriteLine($"Seu saldo atual é: {conta.Saldo:C}");
                break;

            case 4:
                Console.WriteLine("=== TRANSFERÊNCIA ===");
                int numeroDestino = EntradaHelper.LerInteiro("Número da conta destino: ");
                ContaBancaria? destino = banco.BuscarPorNumero(numeroDestino);

                if (destino == null)
                {
                    Console.WriteLine("Conta destino não encontrada!");
                }
                else if (destino.Numero == conta.Numero)
                {
                    Console.WriteLine("Não é possível transferir para a própria conta!");
                }
                else
                {
                    decimal valorTransferencia = EntradaHelper.LerDecimalPositivo($"Valor para transferir para {destino.Titular}: ");
                    if (conta.Transferir(valorTransferencia, destino))
                    {
                        Console.WriteLine($"Transferência realizada! Novo saldo: {conta.Saldo:C}");
                    }
                    else
                    {
                        Console.WriteLine("Saldo insuficiente!");
                    }
                }
                break;

            case 5:
                conta.ExibirExtrato();
                break;

            case 6:
                Console.WriteLine("Saindo da conta...");
                return;
        }
        Console.WriteLine("\nPressione Enter para continuar...");
        Console.ReadLine();
    }
}
