# Enunciado — Sistema Bancário "Banco DevC#"

## Contexto
Você foi contratado para desenvolver o **Banco DevC#**, um sistema bancário em console capaz de gerenciar **várias contas** simultaneamente, com autenticação por senha, histórico detalhado de movimentações e transferências entre clientes.

---

## Requisitos do Sistema

### 1. Menu Inicial (Usuário Deslogado)
Ao iniciar o programa, o usuário deve ver:
```text
=== BANCO DEVC# ===
1 - Criar nova conta
2 - Entrar na conta (Login)
3 - Listar contas cadastradas
4 - Sair
```
- **Criar nova conta:** solicita **Titular**, **Senha** (mínimo 4 caracteres) e **Saldo inicial** (`>= 0`). O sistema gera automaticamente o **número da conta** começando em `1001` (`1001`, `1002`, `1003`...) e exibe esse número ao usuário.
- **Entrar na conta:** solicita **Número da conta** e **Senha**. Se a conta existir e a senha conferir, abre o **Menu da Conta**. Caso contrário, exibe `"Conta ou senha inválida!"`.
- **Listar contas cadastradas:** exibe apenas o **número** e o **titular** de cada conta (nunca exibe senha nem saldo!). Se não houver contas, avisa `"Nenhuma conta cadastrada."`.
- **Sair:** encerra o sistema.

---

### 2. Menu da Conta (Usuário Logado)
```text
=== CONTA #1001 - MATHEUS ===
1 - Ver saldo
2 - Depositar
3 - Sacar
4 - Transferir
5 - Ver extrato
6 - Deslogar
```
- **Ver saldo:** exibe o saldo atual formatado em reais (`:C`).
- **Depositar:** solicita um valor positivo (`> 0`) e uma descrição (ex: `"Salário"`). Atualiza o saldo e registra no extrato.
- **Sacar:** solicita um valor positivo (`> 0`). Só permite sacar se houver saldo suficiente; registra no extrato.
- **Transferir:** solicita o **número da conta destino** e o **valor**. Regras:
  - A conta destino precisa existir.
  - Não pode transferir para a própria conta (`destino.Numero == contaLogada.Numero`).
  - Precisa ter saldo suficiente.
  - Registra a saída no extrato de quem enviou e a entrada no extrato de quem recebeu!
- **Ver extrato:** exibe todas as movimentações da conta com **data/hora**, **tipo**, **valor** e **descrição**, finalizando com o **saldo atual**.
  ```text
  === EXTRATO DA CONTA #1001 (Matheus) ===
  [03/12 10:05] Abertura: +R$ 100,00 (Saldo inicial)
  [03/12 10:07] Depósito: +R$ 250,00 (Freelance)
  [03/12 10:10] Transferência enviada: -R$ 50,00 (Para Ana #1002)
  ----------------------------------------
  Saldo atual: R$ 300,00
  ```
- **Deslogar:** volta para o **Menu Inicial** (sem perder as contas na memória!).

---

### 3. Regras Gerais de Qualidade
- O programa **nunca pode quebrar** com erro se o usuário digitar letras onde deveria digitar números, valores negativos ou campos vazios.
- O `Saldo` e a `_senha` devem ser protegidos com **encapsulamento** (`private` / `private set`).
- Cada responsabilidade deve ficar na sua pasta (`Utils/`, `Models/`, `Services/`, `Program.cs`).
