namespace Aula07Linq.Models;

public class Venda
{
    public string Produto { get; }
    public string Categoria { get; }
    public decimal PrecoUnitario { get; }
    public int Quantidade { get; }
    public string Cidade { get; }

    // Propriedade calculada (atalho moderno em C# com '=>')
    public decimal Total => PrecoUnitario * Quantidade;

    public Venda(string produto, string categoria, decimal precoUnitario, int quantidade, string cidade)
    {
        Produto = produto;
        Categoria = categoria;
        PrecoUnitario = precoUnitario;
        Quantidade = quantidade;
        Cidade = cidade;
    }
}
