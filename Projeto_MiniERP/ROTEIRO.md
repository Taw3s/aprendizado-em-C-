# Roteiro de Construção — Mini ERP DevC#

Construa **uma fase por vez**, testando com `dotnet build Projeto_MiniERP` ao final de cada fase!

---

## Fase 1 — Ferramentas (`Utils/EntradaHelper.cs` e `Storage/JsonStorage.cs`)
- [ ] `Utils/EntradaHelper.cs`:
  - `LerTextoObrigatorio(string mensagem)`
  - `LerDecimalPositivo(string mensagem, bool permitirZero = false)` *(com `CultureInfo("pt-BR")` e `NumberStyles.AllowDecimalPoint`!)*
  - `LerInteiro(string mensagem, int minimo = 0, int maximo = int.MaxValue)`
- [ ] `Storage/JsonStorage.cs` *(usando Generics `<T>` pra servir pra QUALQUER lista!)*:
  - `public static void Salvar<T>(string caminho, List<T> dados)` *(dica: cria a pasta `dados/` automaticamente com `Directory.CreateDirectory(...)` antes de salvar!)*
  - `public static List<T> Carregar<T>(string caminho)` *(com `File.Exists` + `try / catch`)*

## Fase 2 — Modelos (`Models/`)
- [ ] `Models/Produto.cs`:
  - Propriedades: `Id`, `Nome`, `Categoria`, `Preco`, `Estoque`
  - Métodos de negócio: `ReporEstoque(int qtd)` e `BaixarEstoque(int qtd)` (retornando `bool`, barrando `<= 0` ou `qtd > Estoque`!)
- [ ] `Models/ItemVenda.cs`:
  - Propriedades: `ProdutoId`, `NomeProduto`, `Categoria`, `PrecoUnitario`, `Quantidade`
  - Propriedade calculada: `public decimal Subtotal => PrecoUnitario * Quantidade;`
- [ ] `Models/Venda.cs`:
  - Propriedades: `Id`, `Data`, `Cliente`, `Itens` (`List<ItemVenda>`)
  - Propriedade calculada: `public decimal Total => Itens.Sum(i => i.Subtotal);`

## Fase 3 — Gerente de Estoque (`Services/EstoqueService.cs`)
- [ ] Carrega `produtos.json` no construtor (`JsonStorage.Carregar<Produto>(...)`)
- [ ] Métodos: `CadastrarProduto`, `ListarProdutos`, `BuscarPorId`, `ReporEstoque`, `ListarEstoqueBaixo` (LINQ `.Where`), `Salvar`

## Fase 4 — Gerente de Vendas (`Services/VendaService.cs`)
- [ ] Carrega `vendas.json` no construtor
- [ ] Métodos: `RegistrarVenda(string cliente, List<ItemVenda> itens, EstoqueService estoque)` (baixa estoque + salva os 2 JSONs!), `ListarVendas`, `ObterTodas()`

## Fase 5 — Dashboard LINQ & Exportação CSV (`Services/RelatorioService.cs`)
- [ ] `ExibirDashboard(List<Venda> vendas, List<Produto> produtos)` usando `Sum`, `Average`, `Count`, `SelectMany` + `GroupBy` + `OrderByDescending` + `Take(3)`!
- [ ] `ExportarVendasCsv(List<Venda> vendas, string caminhoCsv)` usando `StringBuilder` + `File.WriteAllText(..., Encoding.UTF8)`!

## Fase 6 — Menus no `Program.cs` + Portfólio no GitHub
- [ ] Montar o Menu Principal + Submenu de Estoque + Fluxo de Nova Venda no `Program.cs`.
- [ ] Testar tudo de ponta a ponta (cadastrar produtos, vender, fechar, reabrir, ver Dashboard e abrir o `.csv` no Excel!).
- [ ] Escrever um `README.md` caprichado dentro de `Projeto_MiniERP/` e publicar no GitHub!
