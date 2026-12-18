# Enunciado — Mini ERP: Estoque, Vendas & Relatórios de Dados

## Para que este sistema serve?
Você vai construir o **Mini ERP DevC#**, um sistema de gestão comercial em console que simula o back-office de uma loja real:
- Controla o **catálogo de produtos e estoque** (entrada, baixa automática nas vendas e alerta de estoque baixo).
- Registra **vendas com múltiplos itens** (estilo carrinho de supermercado!).
- Gera um **Dashboard Analítico com LINQ** (faturamento total, ticket médio, Top produtos, vendas por categoria).
- Salva tudo automaticamente em **arquivos JSON** (`dados/produtos.json` e `dados/vendas.json`) para não perder nada ao fechar.
- **Exporta relatórios em `.csv`** prontos para abrir no **Excel** ou **Power BI**!

---

## Arquitetura das Pastas (O que cada pasta faz)

```text
Projeto_MiniERP/
├── Models/                    → "O que existe na loja" (dados + regras de cada entidade)
│   ├── Produto.cs             → Id, Nome, Categoria, Preco, Estoque (+ Repor / BaixarEstoque)
│   ├── ItemVenda.cs           → 1 item dentro de uma venda (ProdutoId, NomeProduto, Categoria, PrecoUnitario, Quantidade, Subtotal)
│   └── Venda.cs               → Id, Data, Cliente, Itens (List<ItemVenda>), Total
├── Storage/                   → "O banco de dados em arquivo" (leitura/escrita JSON e CSV)
│   └── JsonStorage.cs         → Salvar<T> e Carregar<T> genéricos para qualquer lista!
├── Services/                  → "Os gerentes da loja" (lógica de negócio e relatórios)
│   ├── EstoqueService.cs      → Cadastrar, listar, buscar, repor estoque, alertas de estoque baixo
│   ├── VendaService.cs        → Registrar venda (validando e dando baixa no estoque!), listar histórico
│   └── RelatorioService.cs    → Dashboard LINQ + Exportar vendas para arquivo .csv!
├── Utils/                     → "O teclado validado"
│   └── EntradaHelper.cs       → LerTexto, LerDecimalPositivo (pt-BR!), LerInteiro
└── Program.cs                 → "A tela / menus"
```

---

## Telas e Funcionalidades Obrigatórias

### Menu Principal
```text
=== MINI ERP DEVC# ===
1 - Gestão de Estoque
2 - Registrar Nova Venda
3 - Histórico de Vendas
4 - Dashboard & Relatórios (LINQ)
5 - Exportar Relatório CSV (Excel)
6 - Sair
```

### 1. Gestão de Estoque (Submenu)
- **Cadastrar produto:** lê `Nome`, `Categoria`, `Preco` (`> 0`) e `Estoque` inicial (`>= 0`). Gera `Id` automático (`1`, `2`, `3`...) e salva em `dados/produtos.json`.
- **Listar produtos:** mostra `#Id | Nome (Categoria) | Preço | Estoque`.
- **Repor estoque:** pede o `Id` do produto e a quantidade a adicionar (`> 0`), atualiza e salva no JSON.
- **Alerta de estoque baixo:** usa LINQ `.Where(p => p.Estoque <= 5)` para listar produtos que precisam de reposição!

### 2. Registrar Nova Venda
- Pede o **nome do cliente**.
- Entra em um loop para adicionar **vários itens** à venda (até o usuário digitar `0` no Id do produto):
  - Mostra os produtos disponíveis.
  - Pede o `Id` do produto e a `Quantidade`.
  - **Regra de negócio:** verifica se o produto existe **e** se tem estoque suficiente!
  - Adiciona um `ItemVenda` na lista de itens da venda.
- Ao finalizar (se tiver pelo menos 1 item):
  - Dá **baixa no estoque** de cada produto vendido e salva `produtos.json`.
  - Cria a `Venda` (com `Id` automático e `Data = DateTime.Now`), adiciona na lista e salva `vendas.json`.
  - Imprime o cupom da venda com o **Total**!

### 3. Histórico de Vendas
- Lista todas as vendas já registradas (`#Id | Data | Cliente | Qtd itens | Total`).

### 4. Dashboard & Relatórios (LINQ — o coração de Dados!)
Exibe um painel calculado 100% com LINQ:
- **Faturamento total:** `vendas.Sum(v => v.Total)`
- **Total de vendas realizadas:** `vendas.Count`
- **Ticket médio:** `vendas.Average(v => v.Total)` *(se houver vendas!)*
- **Faturamento por Categoria:** `GroupBy` nos itens vendidos + `Sum`!
- **Top 3 produtos mais vendidos (em quantidade ou faturamento):** `GroupBy` + `OrderByDescending` + `Take(3)`!
- **Produtos com estoque crítico (`<= 5`):** `Count` + listagem!

### 5. Exportar Relatório CSV (Excel / Power BI)
Gera o arquivo **`dados/relatorio_vendas.csv`** separado por ponto e vírgula `;` (padrão do Excel no Brasil!):
```csv
VendaId;Data;Cliente;Produto;Categoria;Quantidade;PrecoUnitario;Subtotal
1;05/12/2026 09:30;Matheus;Teclado Mecânico;Periféricos;2;350,00;700,00
1;05/12/2026 09:30;Matheus;Mouse Gamer;Periféricos;1;180,00;180,00
```
*(Basta clicar duas vezes no `.csv` gerado que ele abre em tabela prontinha no Excel!)*

---

## Regras de Qualidade (Nível Portfólio!)
- Validação de dinheiro em **pt-BR** (`NumberStyles.AllowDecimalPoint`, sem transformar `10.50` em `1050`).
- Regras de estoque (`BaixarEstoque` / `ReporEstoque`) protegidas **dentro** da classe `Produto`.
- Todos os dados persistem em `dados/produtos.json` e `dados/vendas.json` com `try / catch`.
