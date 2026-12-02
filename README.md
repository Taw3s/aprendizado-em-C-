# Aprendizado em C# (.NET 10)

Repositório com meus exercícios e projetos práticos aprendendo **C# do zero**.

## Estrutura das Aulas

| Pasta | Conteúdo | Projeto |
|---|---|---|
| `01-05_SistemaCaixa/` | Variáveis, tipos (`decimal`, `int`, `string`), `TryParse`, `if/else`, `switch` com tuplas, loops (`while`), `List<T>`, `foreach` e métodos | Sistema de Caixa com cupom fiscal |
| `05_BoletimMetodos/` | Treino focado em métodos (`string`, `double`, `List<double>`, `void`) e `for` | Boletim Escolar |
| `06_MiniBancoPOO/` | Introdução à Orientação a Objetos (Classes, Propriedades, Construtores, Encapsulamento e Métodos) | Mini Banco (`ContaBancaria`) |

## Como rodar qualquer aula

No terminal (na raiz do repositório):

```bash
dotnet run --project 01-05_SistemaCaixa
dotnet run --project 05_BoletimMetodos
dotnet run --project 06_MiniBancoPOO
```

Ou entrando na pasta da aula:

```bash
cd 06_MiniBancoPOO
dotnet run
```
