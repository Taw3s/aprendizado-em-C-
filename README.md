# Aprendizado em C# (.NET 10)

Repositório com meus exercícios, colinhas e projetos práticos aprendendo **C# do zero**.

## Estrutura do Repositório

| Pasta | Conteúdo |
|---|---|
| `Colinhas/` | Guias rápidos de sintaxe, `TryParse`, loops, `List<T>`, métodos, POO, LINQ, JSON e erros comuns |
| `01-05_SistemaCaixa/` | Aulas 1 a 5: Variáveis, `TryParse`, `if/else`, `switch` com tuplas, `while`, `List<T>`, `foreach` e métodos |
| `05_BoletimMetodos/` | Treino focado em métodos (`string`, `double`, `List<double>`, `void`) e `for` |
| `06_MiniBancoPOO/` | Aula 6: Introdução a POO (`ContaBancaria` com propriedades, construtor, extrato e transferência) |
| `07_Linq/` | Aula 7: LINQ & Expressões Lambda (análise de dados em uma base de vendas) |
| `08_ArquivosJson/` | Aula 8: Persistência em JSON (`System.Text.Json`) e `try / catch` |
| `Projeto_SistemaBanco/` | **Projeto 1:** Sistema Bancário em console com arquitetura em camadas e PBKDF2 |
| `Projeto_MiniERP/` | **Projeto de Portfólio:** Mini ERP (Estoque, Vendas, Dashboard LINQ, JSON e Exportação CSV) |

## Como rodar qualquer projeto

No terminal (na raiz do repositório):

```bash
dotnet run --project 01-05_SistemaCaixa
dotnet run --project 05_BoletimMetodos
dotnet run --project 06_MiniBancoPOO
dotnet run --project 07_Linq
dotnet run --project 08_ArquivosJson
dotnet run --project Projeto_SistemaBanco
dotnet run --project Projeto_MiniERP
```
