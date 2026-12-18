using System.Text.Json.Serialization;

namespace MiniERP.Models;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal Preco { get; set; }

    [JsonInclude]
    public int Estoque { get; private set; }
    
    public Produto(int id, string nome, string categoria, decimal preco, int estoqueInicial)
    {
        Id = id;
        Nome = nome;
        Categoria = categoria;
        Preco = preco;
        Estoque = estoqueInicial >= 0 ? estoqueInicial : 0;
    }

    public bool ReporEstoque(int qtd)
    {
        if (qtd <= 0) return false;

        Estoque += qtd;
        return true;
    }

    public bool BaixarEstoque(int qtd)
    {
        if (qtd <= 0 || qtd > Estoque) return false;

        Estoque -= qtd;
        return true;
    }
}
