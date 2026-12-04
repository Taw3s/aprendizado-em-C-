# Colinha 01 — Tipos, Entrada/Saída e `TryParse`

## 1. Tipos mais usados
```csharp
int idade = 20;            // inteiro
double nota = 8.5;         // decimal genérico (notas, medidas)
decimal saldo = 150.50m;   // dinheiro! Sempre use 'm' no final
string nome = "Matheus";   // texto (aspas duplas)
string? entrada = null;    // '?' significa "pode ser nulo"
bool ativo = true;         // verdadeiro ou falso
```

> **Pegadinha clássica:** `0.15` sem `m` é `double`. Se estiver fazendo conta com `decimal`, coloque `m` (`0.15m`, `500m`).

---

## 2. Escrever no console e formatar textos
- `Console.Write("Texto: ");` → **NÃO** pula linha.
- `Console.WriteLine("Texto");` → **PULA** linha.
- **Sempre coloque `$` antes das aspas** para interpolar variáveis:
```csharp
Console.WriteLine($"Saldo: {saldo:C}");   // R$ 150,50 (moeda do Windows)
Console.WriteLine($"Média: {media:F1}");  // 8,5 (1 casa decimal)
Console.WriteLine($"Total: {total:F2}");  // 150,50 (2 casas decimais)
```

---

## 3. Fórmula sagrada do `TryParse`
Quem tem `.TryParse` é sempre o **TIPO** (`int`, `decimal`, `double`), **nunca** o nome da variável!

```csharp
// FÓRMULA: TIPO.TryParse(texto, out TIPO nomeDaVariavel)

// Exemplo 1: dentro de um if (retorna se for INVÁLIDO)
if (!decimal.TryParse(Console.ReadLine(), out decimal preco) || preco <= 0)
{
    Console.WriteLine("Preço inválido!");
    return;
}

// Exemplo 2: dentro de um while (insiste até acertar)
decimal valor;
while (!decimal.TryParse(Console.ReadLine(), out valor) || valor <= 0)
{
    Console.WriteLine("Valor inválido! Digite novamente:");
}
```

### Atenção com `||` (OU) vs `&&` (E) na validação!
- Testando se está **INVÁLIDO** (use `!` e `||`):
  ```csharp
  if (!double.TryParse(Console.ReadLine(), out double nota) || nota < 0 || nota > 10)
  ```
- Testando se está **VÁLIDO** (sem `!` e com `&&`):
  ```csharp
  if (double.TryParse(Console.ReadLine(), out double nota) && nota >= 0 && nota <= 10)
  {
      return nota;
  }
  ```

---

## 4. Utilidades de `string`
```csharp
string.IsNullOrWhiteSpace(texto)                                  // true se null, "" ou "   "
texto.Trim()                                                      // tira espaços das pontas
texto.ToUpper() / texto.ToLower()                                 // MAIÚSCULAS / minúsculas
texto.Trim().Equals("fim", StringComparison.OrdinalIgnoreCase)    // compara ignorando maiúsculas
```
