# Enunciado — Agenda de Contatos em JSON

## Para que o programa serve?
É uma **Agenda de Contatos** no terminal que salva todos os contatos no arquivo **`contatos.json`** (criado automaticamente quando você adicionar o primeiro contato) e carrega tudo de volta quando o programa abre novamente.

## Modelo pronto (`Models/Contato.cs`)
Cada contato tem 4 propriedades:
- `Id` (`int`) — número identificador único (`1`, `2`, `3`...)
- `Nome` (`string`)
- `Telefone` (`string`)
- `Email` (`string`)

### Como o `contatos.json` vai ficar no disco:
```json
[
  {
    "Id": 1,
    "Nome": "Ana Silva",
    "Telefone": "11 99999-1234",
    "Email": "ana@email.com"
  }
]
```

---

## O que você precisa implementar em `Program.cs`

### 1. Ao abrir o programa
- Carregue `List<Contato> contatos = CarregarContatos(caminhoArquivo);`
- Mostre quantos contatos foram carregados: `=== AGENDA DE CONTATOS (X carregados) ===`

### 2. Menu em `while (true)` com 5 opções:
```text
=== AGENDA DE CONTATOS ===
1 - Adicionar contato
2 - Listar todos os contatos
3 - Buscar contato por nome (LINQ Where!)
4 - Remover contato por Id (LINQ FirstOrDefault!)
5 - Sair
```

- **Opção 1 (Adicionar):**
  - Lê `Nome`, `Telefone` e `Email`.
  - Gera o próximo `Id` automaticamente!
    *(Dica LINQ: `int proximoId = contatos.Count == 0 ? 1 : contatos.Max(c => c.Id) + 1;`)*
  - Cria `new Contato { Id = proximoId, Nome = ..., Telefone = ..., Email = ... }`.
  - Adiciona na lista (`contatos.Add(...)`) e **salva no JSON** (`SalvarContatos(...)`)!

- **Opção 2 (Listar):**
  - Se `contatos.Count == 0`, avisa `"Nenhum contato cadastrado."`.
  - Senão, imprime cada contato com `foreach`:
    `#1 - Ana Silva | Tel: 11 99999-1234 | Email: ana@email.com`

- **Opção 3 (Buscar por nome):**
  - Pede um texto de busca (ex: `"ana"`).
  - Usa LINQ `.Where(c => c.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase)).ToList()`.
  - Mostra os encontrados (ou avisa `"Nenhum contato encontrado."`).

- **Opção 4 (Remover por Id):**
  - Pede o `Id` (`int.TryParse`).
  - Busca com LINQ: `Contato? alvo = contatos.FirstOrDefault(c => c.Id == id);`.
  - Se `alvo == null`, avisa `"Contato não encontrado."`.
  - Senão, remove com `contatos.Remove(alvo);` e **salva no JSON de novo** (`SalvarContatos(...)`)!

- **Opção 5 (Sair):** encerra com `return;`.

### 3. As 2 funções de JSON (escreva do zero, olhando a Colinha 06 só se precisar!)
- `void SalvarContatos(string caminho, List<Contato> lista)`
- `List<Contato> CarregarContatos(string caminho)` *(com `File.Exists` + `try / catch`!)*
