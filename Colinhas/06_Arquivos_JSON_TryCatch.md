# Colinha 06 — Arquivos, JSON (`System.Text.Json`) e `try / catch`

## 1. Salvar e Ler arquivos de texto (`File`)
```csharp
string caminho = "dados.json";

File.WriteAllText(caminho, texto);          // cria ou sobrescreve o arquivo inteiro
string conteudo = File.ReadAllText(caminho); // lê o arquivo inteiro como string
bool existe = File.Exists(caminho);          // verifica se o arquivo existe
```

---

## 2. Converter Objetos ↔ JSON (`using System.Text.Json;`)

### Objeto/Lista → Texto JSON (`Serialize`)
```csharp
var opcoes = new JsonSerializerOptions { WriteIndented = true }; // deixa o JSON bonitinho e indentado
string json = JsonSerializer.Serialize(lista, opcoes);
File.WriteAllText("despesas.json", json);
```

### Texto JSON → Objeto/Lista (`Deserialize`)
```csharp
string json = File.ReadAllText("despesas.json");
List<Despesa> lista = JsonSerializer.Deserialize<List<Despesa>>(json) ?? [];
```
> **O que é aquele `?? []`?** É o operador *null-coalescing* do C#: *"se o lado esquerdo vier `null`, use `[]` (lista vazia) no lugar!"*

---

## 3. Tratamento de Erros (`try / catch`)
Igual ao `try / except` do Python! Impede o programa de crashar quando algo externo falha (arquivo corrompido, disco cheio, rede fora do ar):

```csharp
try
{
    string json = File.ReadAllText(caminho);
    return JsonSerializer.Deserialize<List<Despesa>>(json) ?? [];
}
catch (Exception ex)
{
    Console.WriteLine($"Erro ao ler arquivo: {ex.Message}");
    return [];
}
```
