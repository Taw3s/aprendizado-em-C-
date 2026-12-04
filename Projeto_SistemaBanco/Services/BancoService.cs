using SistemaBanco.Models;

namespace SistemaBanco.Services;

// Fase 3: o "gerente" do banco!
// Guarda a lista de todas as contas (private List<ContaBancaria> _contas = [];)
// e oferece métodos: CriarConta, BuscarContaPorNumero, Autenticar (numero + senha), ListarContas...
public class BancoService
{
    private List<ContaBancaria> _contas = [];
    private int _proximoNumero = 1001;

    public ContaBancaria CriarConta(string titular, string senha, decimal saldoInicial)
    {   
        ContaBancaria novaConta = new ContaBancaria(_proximoNumero, titular, senha, saldoInicial);
        _contas.Add(novaConta);

        _proximoNumero++;

        return novaConta; 

    }
    

    public ContaBancaria? BuscarPorNumero(int numero)
    {
    foreach (ContaBancaria conta in _contas)
    {
        if (conta.Numero == numero)
        {
            return conta;
        }
    }
    return null;
    }

    public ContaBancaria? Login(int numero, string senha)
    {
        ContaBancaria? conta = BuscarPorNumero(numero);
        if (conta != null && conta.ValidarSenha(senha)) {
            return conta;   
        } else {
            return null;
        }
    }

    public void ListarContas()
    {
        if (_contas.Count == 0){
            Console.Write("Nenhuma conta cadastrada.");
            return;
        }
        Console.WriteLine("\n=== LISTA DE CONTAS ===");
        foreach (var conta in _contas)
        {
            Console.WriteLine($"Conta: {conta.Numero} - Titular: {conta.Titular} - Saldo: {conta.Saldo}");
        }
    }
}
