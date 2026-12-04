# Colinha 02 — `if`, `switch`, Loops e `List<T>`

## 1. `if / else if / else`
Declare fora do `if` toda variável que você quiser continuar usando **depois** do `if`:
```csharp
decimal desconto = 0m;

if (subtotal >= 500m)
    desconto = 0.15m;
else if (subtotal >= 200m)
    desconto = 0.10m;
```

---

## 2. `switch` clássico vs `switch` expression

### Clássico (melhor para menus e várias linhas por opção)
```csharp
switch (opcao)
{
    case 1:
        Console.WriteLine("Opção 1");
        break; // obrigatório no C#!
    case 2:
        Console.WriteLine("Opção 2");
        break;
    default:
        Console.WriteLine("Inválido");
        break;
}
```
> **Cuidado:** nunca coloque código *depois* do `break;` dentro de um `case` — ele nunca será executado!

### `switch` expression (melhor para devolver 1 valor ou uma tupla)
```csharp
(string forma, decimal total) = opcao switch
{
    1 => ("Pix", valor * 0.95m),
    2 => ("Débito", valor),
    3 => ("Crédito", valor * 1.05m),
    _ => ("Inválido", valor) // '_' é o default
};
```
> **Lembrete:** o código roda **de cima para baixo** — só use o `switch` *depois* de ler a variável `opcao`.

---

## 3. Loops (`while` e `for`)
```csharp
// Loop de menu (para só com 'break')
while (true)
{
    if (opcao == 0) break;     // sai do loop
    if (invalido) continue;    // pula pro início da próxima volta
}

// Loop contado (1 até 3)
for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"Passo {i}");
}
```

---

## 4. `List<T>` e `foreach`
```csharp
List<string> itens = [];            // cria lista vazia (ou List<ContaBancaria> contas = [];)

itens.Add("Teclado");               // adiciona no final
int qtd = itens.Count;              // tamanho da lista (Count com 'u' e SEM parênteses!)
string primeiro = itens[0];         // acessa por índice
itens.Remove("Teclado");            // remove por valor
itens.RemoveAt(0);                  // remove por índice

// Percorrer todos os itens (o tipo do item tem que bater com o tipo da lista!)
foreach (string item in itens)
{
    Console.WriteLine($"- {item}");
}
```
