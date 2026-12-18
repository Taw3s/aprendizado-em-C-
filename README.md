# Aprendizado em C# (.NET 10)

Repositório com meus exercícios, colinhas e projetos práticos aprendendo **C# do zero**.

## Estrutura do Repositório

```text
├── Colinhas/                    Guias rápidos em Markdown
├── Aulas/                       Aulas práticas em ordem
│   ├── 00_Aquecimento_Retomada/
│   ├── 01_SistemaCaixa/
│   ├── 05_BoletimMetodos/
│   ├── 06_MiniBancoPOO/
│   ├── 07_Linq/
│   ├── 08_ArquivosJson/
│   └── 08B_AgendaContatosJson/
├── Exercicios/                  Listas e reforço prático
│   ├── 01_Reforco_Pratico/      (ex1.cs a ex10/)
│   └── 02_ExerciciosReforco/
└── Projetos/                    Projetos maiores em camadas
    ├── SistemaBanco/
    ├── MiniERP/
    └── GestorFinanceiro/
```

| Pasta | Conteúdo |
|---|---|
| `Colinhas/` | Guias rápidos de sintaxe, `TryParse`, loops, `List<T>`, métodos, POO, LINQ, JSON e erros comuns |
| `Aulas/00_Aquecimento_Retomada/` | Exercício de aquecimento e retomada de fundamentos |
| `Aulas/01_SistemaCaixa/` | Aulas 1 a 5: Variáveis, `TryParse`, `if/else`, `switch` com tuplas, `while`, `List<T>`, `foreach` e métodos |
| `Aulas/05_BoletimMetodos/` | Treino focado em métodos (`string`, `double`, `List<double>`, `void`) e `for` |
| `Aulas/06_MiniBancoPOO/` | Aula 6: Introdução a POO (`ContaBancaria` com propriedades, construtor, extrato e transferência) |
| `Aulas/07_Linq/` | Aula 7: LINQ & Expressões Lambda (análise de dados em uma base de vendas) |
| `Aulas/08_ArquivosJson/` | Aula 8: Persistência em JSON (`System.Text.Json`) e `try / catch` |
| `Aulas/08B_AgendaContatosJson/` | Aula 8B: Agenda de contatos com persistência em JSON |
| `Exercicios/01_Reforco_Pratico/` | Exercícios práticos guiados (`ex1.cs`–`ex10/`): LINQ, operadores `?` e `_`, e múltiplos arquivos |
| `Exercicios/02_ExerciciosReforco/` | Lista de exercícios de reforço em projeto console |
| `Projetos/SistemaBanco/` | **Projeto 1:** Sistema Bancário em console com arquitetura em camadas e PBKDF2 |
| `Projetos/MiniERP/` | **Projeto de Portfólio:** Mini ERP (Estoque, Vendas, Dashboard LINQ, JSON e Exportação CSV) |
| `Projetos/GestorFinanceiro/` | **Projeto:** Gestor Financeiro em console com `Models` e `Services` |

## Como rodar qualquer projeto

No terminal (na raiz do repositório):

```bash
# Aulas
dotnet run --project Aulas/00_Aquecimento_Retomada
dotnet run --project Aulas/01_SistemaCaixa
dotnet run --project Aulas/05_BoletimMetodos
dotnet run --project Aulas/06_MiniBancoPOO
dotnet run --project Aulas/07_Linq
dotnet run --project Aulas/08_ArquivosJson
dotnet run --project Aulas/08B_AgendaContatosJson

# Exercícios
dotnet run --project Exercicios/02_ExerciciosReforco

# Projetos
dotnet run --project Projetos/SistemaBanco
dotnet run --project Projetos/MiniERP
dotnet run --project Projetos/GestorFinanceiro
```
