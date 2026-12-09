using MiniERP.Models;
using MiniERP.Storage;

namespace MiniERP.Services;

// Fase 3: gerencia a lista de produtos e salva/carrega em dados/produtos.json
public class EstoqueService
{
    private readonly string _caminho = "dados/produtos.json";
    private List<Produto> _produtos;

    // Expõe a lista interna para leitura externa
    public List<Produto> Produtos => _produtos;

    // Construtor: executado quando o EstoqueService é iniciado
    public EstoqueService()
    {
        _produtos = JsonStorage.Carregar<Produto>(_caminho);
    }

    public Produto CadastrarProduto(string nome, string categoria, decimal preco, int estoqueInicial)
    {
        // Evita IDs duplicados caso produtos sejam removidos no futuro
        int novoId = _produtos.Any() ? _produtos.Max(p => p.Id) + 1 : 1;

        var produto = new Produto
        {
            Id = novoId,
            Nome = nome,
            Categoria = categoria,
            Preco = preco,
            Estoque = estoqueInicial
        };

        _produtos.Add(produto);
        Salvar();
        return produto;
    }

    public Produto? BuscarPorId(int id)
    {
        return _produtos.FirstOrDefault(p => p.Id == id);
    }

    public List<Produto> ObterEstoqueBaixo(int limite = 5)
    {
        return _produtos.Where(p => p.Estoque <= limite).ToList();
    }

    public bool ReporEstoque(int id, int quantidade)
    {
        var produto = BuscarPorId(id);

        if (produto == null || quantidade <= 0)
        {
            Console.WriteLine("Produto inválido ou quantidade incorreta.");
            return false;
        }

        produto.Estoque += quantidade;
        Salvar();
        return true;
    }

    public void Salvar()
    {
        JsonStorage.Salvar(_caminho, _produtos);
        Console.WriteLine("Estoque salvo com sucesso!");
    }
}
