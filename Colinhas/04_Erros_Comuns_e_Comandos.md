# Colinha 04 — Erros Comuns do Compilador e Comandos

## 1. Como ler erros do compilador C#
Exemplo: `Program.cs(32,15): error CS0103: O nome "preco" não existe no contexto atual`
- **`(32,15)`** → Linha **32**, coluna **15**. Sempre olhe essa linha primeiro!

| Código | Significado | Causa mais comum |
|---|---|---|
| **`CS0103`** | O nome "X" não existe no contexto atual | Erro de digitação no nome (`cupoms` vs `cupom`), variável não declarada, ou usada *antes* de ser criada. |
| **`CS1061`** | 'Tipo' não contém definição para "Y" | Letra minúscula/maiúscula trocada (`conta.saldo` em vez de `conta.Saldo`), erro de digitação (`Cont` em vez de `Count`), ou método marcado como `private` em vez de `public`. |
| **`CS0128`** | Variável local já definida neste escopo | Declarou duas vezes a mesma variável com o tipo na frente (`decimal totalFinal = ...` duas vezes). |
| **`CS0162`** | Código inacessível detectado *(aviso)* | Colocou código depois de um `return;` ou `break;`. |
| **`CS1002`** | `;` esperado | Esqueceu o ponto e vírgula `;` no final da linha. |

> **Regra nº 0:** Sempre aperte **`Ctrl + S`** antes de rodar `dotnet run`! Se o erro apontar algo que você já corrigiu, provavelmente o arquivo não foi salvo.

---

## 2. Comandos do `.NET` (Git Bash)
```bash
dotnet run                              # compila e roda (se estiver DENTRO da pasta do projeto)
dotnet run --project Projeto_SistemaBanco  # roda a partir da pasta raiz
dotnet build                            # só compila pra ver erros, sem executar
dotnet new console -o NomePasta         # cria um projeto de console novo
```

---

## 3. Comandos do `Git` (salvar seu progresso!)
```bash
git status                              # vê o que mudou
git add .                               # prepara todos os arquivos alterados
git commit -m "mensagem do que fiz"     # cria um ponto salvo
git push                                # envia pro GitHub
git pull                                # baixa atualizações (quando trocar de PC)
```
