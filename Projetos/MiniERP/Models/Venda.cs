namespace MiniERP.Models;

// Fase 2: Id, Data, Cliente, Itens (List<ItemVenda>) + Total calculado com LINQ Sum
public class Venda
{
    public int Id { get; set; }
    public DateTime Data { get; set; }
    public string Cliente { get; set; } = "";
    public List<ItemVenda> Itens { get; set; } = [];
    public decimal Total { get { return Itens.Sum(i => i.Subtotal); } }

}
