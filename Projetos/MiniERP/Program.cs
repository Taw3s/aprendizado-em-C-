using MiniERP.Models;
using MiniERP.Services;
using MiniERP.Storage;
using MiniERP.Utils;

Console.WriteLine("=== MINI ERP DEVC# ===");

var estoque = new EstoqueService();
var vendaService = new VendaService();
var relatorioService = new RelatorioService();

while (true)
{
    Console.WriteLine("\n=== MINI ERP DEVC# ===");
    Console.WriteLine("1 - Gestão de Estoque");
    Console.WriteLine("2 - Registrar Nova Venda");
    Console.WriteLine("3 - Histórico de Vendas");
    Console.WriteLine("4 - Dashboard & Relatórios (LINQ)");
    Console.WriteLine("5 - Exportar Relatório CSV (Excel)");
    Console.WriteLine("6 - Sair");

    int opcao = EntradaHelper.LerInteiro("Escolha uma opção: ", 1);

    switch (opcao)
    {
        case 1: MenuEstoque(estoque); break;
        case 2: FluxoNovaVenda(estoque, vendaService); break;
        case 3: ExibirHistorico(vendaService); break;
        case 4: relatorioService.ExibirDashboard(vendaService.Vendas, estoque.Produtos); break;
        case 5: relatorioService.ExportarVendasCsv(vendaService.Vendas); break;
        case 6:
            Console.WriteLine("Até logo!");
            return;
        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
}

void MenuEstoque(EstoqueService estoque)
{
    while (true)
    {
        Console.WriteLine("\n--- GESTÃO DE ESTOQUE ---");
        Console.WriteLine("1 - Cadastrar Produto");
        Console.WriteLine("2 - Listar Produtos");
        Console.WriteLine("3 - Repor Estoque");
        Console.WriteLine("0 - Voltar");

        int op = EntradaHelper.LerInteiro("Opção: ", 0);
        if (op == 0) return;

        switch (op)
        {
            case 1:
                string nome = EntradaHelper.LerTextoObrigatorio("Nome do produto: ");
                string cat = EntradaHelper.LerTextoObrigatorio("Categoria: ");
                decimal preco = EntradaHelper.LerDecimalPositivo("Preço: ");
                int qtd = EntradaHelper.LerInteiro("Estoque inicial: ", 0);
                var p = estoque.CadastrarProduto(nome, cat, preco, qtd);
                Console.WriteLine($"Produto #{p.Id} ({p.Nome}) cadastrado!");
                break;

            case 2:
                if (estoque.Produtos.Count == 0) { Console.WriteLine("Nenhum produto cadastrado."); break; }
                foreach (var item in estoque.Produtos)
                    Console.WriteLine($"#{item.Id} | {item.Nome} ({item.Categoria}) | {item.Preco:C} | Estoque: {item.Estoque}");
                break;

            case 3:
                int id = EntradaHelper.LerInteiro("Id do produto: ", 1);
                int repor = EntradaHelper.LerInteiro("Quantidade a repor: ", 1);
                if (estoque.ReporEstoque(id, repor))
                    Console.WriteLine("Estoque atualizado!");
                break;

            case 4:
                var baixos = estoque.ObterEstoqueBaixo();
                if (baixos.Count == 0) Console.WriteLine("Nenhum produto com estoque baixo!");
                else foreach (var b in baixos) Console.WriteLine($"#{b.Id} {b.Nome}: {b.Estoque} un.");
                break;

            default:
                Console.WriteLine("Opção inválida!");
                break;
        }
    }
}

void FluxoNovaVenda(EstoqueService estoque, VendaService vendaService)
{
    if (estoque.Produtos.Count == 0)
    {
        Console.WriteLine("Cadastre produtos antes de vender!");
        return;
    }

    string cliente = EntradaHelper.LerTextoObrigatorio("Nome do cliente: ");
    List<ItemVenda> carrinho = [];

    while (true)
    {
        Console.WriteLine("\nProdutos disponíveis:");
        foreach (var p in estoque.Produtos)
            Console.WriteLine($"#{p.Id} - {p.Nome} | {p.Preco:C} | Estoque: {p.Estoque}");

        int id = EntradaHelper.LerInteiro("Id do produto (ou 0 para finalizar venda): ", 0);
        if (id == 0) break;

        var prod = estoque.BuscarPorId(id);
        if (prod == null)
        {
            Console.WriteLine("Produto não encontrado!");
            continue;
        }

        int qtd = EntradaHelper.LerInteiro("Quantidade: ", 1);
        carrinho.Add(new ItemVenda
        {
            ProdutoId = prod.Id,
            NomeProduto = prod.Nome,
            Categoria = prod.Categoria,
            PrecoUnitario = prod.Preco,
            Quantidade = qtd
        });
        Console.WriteLine($"Adicionado: {qtd}x {prod.Nome}!");
    }

    var venda = vendaService.RegistrarVenda(cliente, carrinho, estoque);
    if (venda == null)
        Console.WriteLine("Venda cancelada (carrinho vazio ou estoque insuficiente).");
    else
        Console.WriteLine($"Venda #{venda.Id} registrada! Total: {venda.Total:C}");
}

void ExibirHistorico(VendaService vendaService)
{
    if (vendaService.Vendas.Count == 0)
    {
        Console.WriteLine("Nenhuma venda registrada.");
        return;
    }

    foreach (var v in vendaService.Vendas)
        Console.WriteLine($"Venda #{v.Id} | Cliente: {v.Cliente} | Total: {v.Total:C}");
}
