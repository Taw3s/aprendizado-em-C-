# Enunciado — Gestor Financeiro Pessoal (Projeto Raiz — 100% na Mão!)

## A regra deste projeto
- **Apenas 3 arquivos** (pra você nunca se perder nas pastas!).
- **100% escrito por você**, consultando apenas a pasta `Colinhas/` (especialmente a `07_Guia_Decisao_Se_Pedir_X_Use_Y.md`).
- Reúne **TUDO** que vimos: `decimal` + `pt-BR`, `while` + `TryParse`, `switch`, POO, **todos os 7 LINQs** e **JSON + `try/catch`**.

---

## O que os 3 arquivos fazem

### Arquivo 1: `Models/Lancamento.cs` *(1 receita ou 1 despesa)*
Propriedades públicas (`{ get; set; }` pra funcionar fácil com JSON):
- `Id` (`int`)
- `Descricao` (`string`, padrão `""`)
- `Categoria` (`string`, padrão `""`)
- `Tipo` (`string`, padrão `""` — será `"Receita"` ou `"Despesa"`)
- `Valor` (`decimal`)
- `Data` (`DateTime`, padrão `DateTime.Now`)

Método útil dentro da classe:
- `public string Formatar()` → retorna algo como:
  `"#1 [17/12] +R$ 2.500,00 | Salário (Trabalho)"` *(se `"Receita"`, mostra `+`; se `"Despesa"`, mostra `-`!)*

---

### Arquivo 2: `Services/FinanceiroService.cs` *(o cérebro — JSON + LINQ!)*
Guarda `private readonly string _caminho = "lancamentos.json";` e `private List<Lancamento> _lancamentos;`.
- **Construtor:** carrega `_lancamentos` do JSON (`Carregar()` com `File.Exists` + `try/catch`).
- **Métodos públicos:**
  1. `public List<Lancamento> ObterTodos()` → retorna `_lancamentos`.
  2. `public Lancamento Adicionar(string descricao, string categoria, string tipo, decimal valor)` → se `valor <= 0` lance `ArgumentException`; gera `Id` com `.Max(l => l.Id) + 1`, adiciona, chama `Salvar()` e retorna.
  3. `public bool RemoverPorId(int id)` → busca com **`FirstOrDefault`**, remove, chama `Salvar()` e retorna `true/false`.
  4. `public decimal CalcularSaldo()` → **`Where(...).Sum(...)`** das `"Receita"` menos **`Where(...).Sum(...)`** das `"Despesa"`!
  5. `public List<Lancamento> Top3MaioresDespesas()` → **`Where`** (`"Despesa"`) + **`OrderByDescending`** (`Valor`) + **`Take(3)`** + `.ToList()`.
  6. `public void ExibirResumoDespesasPorCategoria()` → **`Where`** (`"Despesa"`) + **`GroupBy`** (`Categoria`) imprimindo `g.Key`, `g.Count()` e `g.Sum(l => l.Valor):C`!
- **Métodos privados:** `Salvar()` e `Carregar()`.

---

### Arquivo 3: `Program.cs` *(o menu limpo)*
```text
=== GESTOR FINANCEIRO (Saldo: R$ 1.250,00) ===
1 - Nova Receita
2 - Nova Despesa
3 - Listar Lançamentos
4 - Remover por Id
5 - Relatório LINQ (Top 3 gastos + Gastos por Categoria)
6 - Sair
```
- Use `decimal.TryParse(..., NumberStyles.AllowDecimalPoint, new CultureInfo("pt-BR"), out decimal valor)` pra ler dinheiro!
- No título do menu, mostre o saldo sempre atualizado chamando `service.CalcularSaldo()`.
