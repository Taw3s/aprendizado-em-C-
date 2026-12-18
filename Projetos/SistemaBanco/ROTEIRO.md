# Roteiro — Projeto Sistema Bancário em C#

Um projeto completo para você juntar **tudo** o que aprendeu (tipos, `TryParse`, `if/switch`, loops, `List<T>`, métodos e POO) usando uma arquitetura real de mercado!

## Arquitetura das Pastas

```text
Projeto_SistemaBanco/
├── Models/          → "O que existe no banco" (dados e regras de cada entidade)
│   ├── Transacao.cs
│   └── ContaBancaria.cs
├── Services/        → "O gerente do banco" (gerencia várias contas, login, buscas)
│   └── BancoService.cs
├── Utils/           → "Ferramentas de apoio" (leitura segura no terminal)
│   └── EntradaHelper.cs
└── Program.cs       → "A tela / menus" (conversa com o usuário e chama o resto)
```

---

## Fase 1 — Ferramentas e Transações
- [ ] Em `Utils/EntradaHelper.cs`, crie métodos `public static`:
  - `LerTextoObrigatorio(string mensagem)`
  - `LerDecimalPositivo(string mensagem)`
  - `LerInteiro(string mensagem, int minimo = 1, int maximo = int.MaxValue)`
- [ ] Em `Models/Transacao.cs`, crie a classe `Transacao`:
  - Propriedades (`{ get; }`): `DateTime Data`, `string Tipo`, `decimal Valor`, `string Descricao`
  - Construtor recebendo `(string tipo, decimal valor, string descricao)` e preenchendo `Data = DateTime.Now;`
  - Método `public string Formatar()` devolvendo algo como `"[03/12 09:50] Depósito: +R$ 100,00 (Pix)"` *(dica: `{Data:dd/MM HH:mm}`)*

## Fase 2 — Conta Bancária Completa
- [ ] Em `Models/ContaBancaria.cs`, crie a classe `ContaBancaria`:
  - Propriedades: `int Numero { get; }`, `string Titular { get; }`, `decimal Saldo { get; private set; }`
  - Campos privados: `private string _senha;` e `private List<Transacao> _extrato = [];`
  - Construtor recebendo `(int numero, string titular, string senha, decimal saldoInicial = 0m)`
  - Métodos:
    - `public bool ValidarSenha(string senha)`
    - `public void Depositar(decimal valor, string descricao = "Depósito")`
    - `public bool Sacar(decimal valor, string descricao = "Saque")`
    - `public bool Transferir(decimal valor, ContaBancaria destino)` *(registrando a descrição com o nome do destinatário/remetente!)*
    - `public void ExibirExtrato()` *(usando `foreach` na lista de `Transacao`!)*

## Fase 3 — O Gerente do Banco (`BancoService`)
- [ ] Em `Services/BancoService.cs`:
  - Guarde `private List<ContaBancaria> _contas = [];` e `private int _proximoNumero = 1001;`
  - Crie métodos:
    - `public ContaBancaria CriarConta(string titular, string senha, decimal saldoInicial)` *(gera o número automático `_proximoNumero++`, adiciona em `_contas` e retorna a conta!)*
    - `public ContaBancaria? BuscarPorNumero(int numero)` *(usa `foreach` em `_contas`; se achar retorna a conta, se não achar retorna `null`)*
    - `public ContaBancaria? Login(int numero, string senha)` *(busca a conta e checa `ValidarSenha(senha)`)*
    - `public void ListarContas()` *(mostra número e titular de todas as contas cadastradas — ótimo para saber pra quem transferir!)*

## Fase 4 — Menus no `Program.cs` (Tela Inicial + Tela Logada)
- [ ] **Menu Inicial (deslogado):**
  1. Criar nova conta
  2. Entrar na conta (número + senha)
  3. Listar contas existentes
  4. Sair
- [ ] **Menu da Conta (quando logar!):**
  1. Ver saldo
  2. Depositar
  3. Sacar
  4. Transferir para outra conta *(busca a conta destino pelo número!)*
  5. Ver extrato completo
  6. Deslogar *(volta pro Menu Inicial)*

## Fase 5 — Desafios Extras (quando quiser turbinar!)
- [ ] **Cheque Especial / Limite:** permitir sacar até `Saldo + Limite`, cobrando taxa se ficar negativo.
- [ ] **Simulador de Empréstimo / Parcelas:** escolher valor e número de parcelas com juros simples ou compostos.
- [ ] **Alterar Senha:** pedir senha atual antes de trocar pela nova.
- [ ] **Salvar e Carregar em arquivo (`.txt` ou `.json`)** — quando quiser, eu te ensino a persistir os dados pra não perder quando fechar o programa!
