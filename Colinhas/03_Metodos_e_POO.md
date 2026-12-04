# Colinha 03 — Métodos e Orientação a Objetos (POO)

## 1. Métodos (Funções)
```csharp
// TipoRetorno NomeEmPascalCase(tipo param1, tipo param2 = valorPadrao)
int LerInteiro(string mensagem, int minimo = 1, int maximo = int.MaxValue)
{
    int valor;
    Console.Write(mensagem);
    while (!int.TryParse(Console.ReadLine(), out valor) || valor < minimo || valor > maximo)
    {
        Console.WriteLine($"Digite um número entre {minimo} e {maximo}:");
    }
    return valor; // o return fica FORA do while de erro!
}
```

### Regras de ouro para métodos
- Os **parâmetros já chegam prontos** — não precisa recriar nem sobrescrever eles dentro da função.
- Se o método **não devolve nada**, o tipo de retorno é **`void`** (e não tem `return valor;`).
- No `Program.cs`, você pode chamar funções lá em cima e defini-las **lá embaixo**.

---

## 2. Anatomia de uma Classe em C#
```csharp
namespace SistemaBanco.Models; // pasta onde o arquivo está

public class ContaBancaria
{
    // 1. Campos privados (só a própria classe acessa; convenção: começar com '_')
    private List<string> _extrato = [];

    // 2. Propriedades públicas (PascalCase!)
    public int Numero { get; }                   // só leitura
    public string Titular { get; }               // só leitura
    public decimal Saldo { get; private set; }   // todos leem, só a classe altera!

    // 3. Construtor (mesmo nome da classe, SEM tipo de retorno)
    public ContaBancaria(int numero, string titular, decimal saldoInicial = 0m)
    {
        Numero = numero;
        Titular = titular;
        Saldo = saldoInicial;
        _extrato.Add($"Conta criada com saldo: {saldoInicial:C}");
    }

    // 4. Métodos públicos (o que o mundo de fora pode chamar)
    public void Depositar(decimal valor)
    {
        Saldo += valor;
        _extrato.Add($"Depósito: +{valor:C}");
    }

    public bool Sacar(decimal valor)
    {
        if (valor > Saldo) return false;
        Saldo -= valor;
        _extrato.Add($"Saque: -{valor:C}");
        return true;
    }

    public bool Transferir(decimal valor, ContaBancaria destino)
    {
        if (!Sacar(valor)) return false;
        destino.Depositar(valor);
        return true;
    }
}
```

---

## 3. `public` vs `private`
- **`public`**: qualquer outro arquivo (como `Program.cs`) pode acessar/chamar (`conta.Saldo`, `conta.ExibirExtrato()`).
- **`private`**: só a própria classe pode acessar (`_extrato`, `private set`). Protege as regras!

---

## 4. `namespace` e `using` (quando o projeto tem pastas!)
Quando você organiza classes em pastas (`Models/`, `Services/`, `Utils/`):
- No topo do arquivo dentro de `Models/`:
  ```csharp
  namespace SistemaBanco.Models;
  ```
- No `Program.cs` (ou outro arquivo que queira usar aquela classe):
  ```csharp
  using SistemaBanco.Models;
  using SistemaBanco.Services;
  using SistemaBanco.Utils;
  ```
> É tipo o `from models import ContaBancaria` do Python, só que importando a pasta (namespace) inteira de uma vez!
