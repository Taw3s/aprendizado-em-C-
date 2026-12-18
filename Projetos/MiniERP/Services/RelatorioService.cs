using System.Text;
using MiniERP.Models;

namespace MiniERP.Services;

// Fase 5: Dashboard analítico com LINQ + exportação de relatório CSV para Excel / Power BI
public class RelatorioService
{
    public void ExibirDashboard(List<Venda> vendas, List<Produto> produtos)
    {
        Console.WriteLine("\n=== DASHBOARD ANALÍTICO ===");

        if (vendas.Count == 0)
        {
            Console.WriteLine("Nenhuma venda registrada ainda.");
        }
        else
        {
            // 1. Indicadores gerais (Sum, Count, Average)
            Console.WriteLine($"Faturamento total: {vendas.Sum(v => v.Total):C}");
            Console.WriteLine($"Total de vendas:   {vendas.Count}");
            Console.WriteLine($"Ticket médio:      {vendas.Average(v => v.Total):C}");

            // 2. Junta todos os itens de todas as vendas numa lista só
            var todosItens = vendas.SelectMany(v => v.Itens).ToList();

            // 3. Faturamento por categoria (GroupBy + Sum)
            Console.WriteLine("\n--- Faturamento por Categoria ---");
            foreach (var g in todosItens.GroupBy(i => i.Categoria))
            {
                Console.WriteLine($"- {g.Key}: {g.Sum(i => i.Subtotal):C}");
            }

            // 4. Top 3 produtos por faturamento (GroupBy + OrderByDescending + Take)
            Console.WriteLine("\n--- Top 3 Produtos ---");
            var top3 = todosItens
                .GroupBy(i => i.NomeProduto)
                .OrderByDescending(g => g.Sum(i => i.Subtotal))
                .Take(3);

            foreach (var g in top3)
            {
                Console.WriteLine($"- {g.Key}: {g.Sum(i => i.Quantidade)} un. ({g.Sum(i => i.Subtotal):C})");
            }
        }

        // 5. Alerta de estoque baixo (Where)
        var estoqueBaixo = produtos.Where(p => p.Estoque <= 5).ToList();
        Console.WriteLine($"\n--- Alerta de Estoque Baixo ({estoqueBaixo.Count}) ---");
        foreach (var p in estoqueBaixo)
        {
            Console.WriteLine($"- #{p.Id} {p.Nome}: apenas {p.Estoque} un.");
        }
    }

    public void ExportarVendasCsv(List<Venda> vendas, string caminhoCsv = "dados/relatorio_vendas.csv")
    {
        string? pasta = Path.GetDirectoryName(caminhoCsv);
        if (!string.IsNullOrEmpty(pasta))
            Directory.CreateDirectory(pasta);

        var sb = new StringBuilder();
        sb.AppendLine("VendaId;Data;Cliente;Produto;Categoria;Quantidade;PrecoUnitario;Subtotal");

        foreach (var v in vendas)
        {
            foreach (var item in v.Itens)
            {
                sb.AppendLine($"{v.Id};{v.Data:dd/MM/yyyy HH:mm};{v.Cliente};{item.NomeProduto};{item.Categoria};{item.Quantidade};{item.PrecoUnitario:F2};{item.Subtotal:F2}");
            }
        }

        // UTF8 com BOM (true) garante que o Excel no Windows abra acentos (ç, ã, é) certinho!
        File.WriteAllText(caminhoCsv, sb.ToString(), new UTF8Encoding(true));
        Console.WriteLine($"Relatório exportado em: {caminhoCsv}");
    }

}
