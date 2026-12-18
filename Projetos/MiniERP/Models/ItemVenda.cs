namespace MiniERP.Models;

// Fase 2: ProdutoId, NomeProduto, Categoria, PrecoUnitario, Quantidade + Subtotal calculado
public class ItemVenda
{
    public int ProdutoId { get; set; }
    public string NomeProduto { get; set; } = "";
    public string Categoria { get; set; } = "";
    public decimal PrecoUnitario { get; set; }
    public int Quantidade { get; set; }
    public decimal Subtotal { get { return PrecoUnitario * Quantidade; } }

}
