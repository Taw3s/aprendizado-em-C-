using MiniERP.Models;   // Enxerga as classes Venda, ItemVenda e Produto
using MiniERP.Storage;  // Enxerga o JsonStorage (Salvar / Carregar)

namespace MiniERP.Services;

// Fase 4: o "Gerente de Vendas" — valida estoque, dá baixa, cria a venda e salva no JSON
public class VendaService
{
    // Caminho fixo onde o histórico de vendas será salvo no disco
    private const string CaminhoArquivo = "dados/vendas.json";

    // Lista privada com todas as vendas (só o VendaService pode adicionar novas vendas)
    private List<Venda> _vendas;

    // Propriedade só de leitura que permite ao Program.cs e RelatorioService consultar as vendas
    public List<Venda> Vendas => _vendas;

    // Construtor: roda automaticamente no 'new VendaService()' e já carrega o vendas.json do disco
    public VendaService()
    {
        _vendas = JsonStorage.Carregar<Venda>(CaminhoArquivo);
    }

    // Registra uma nova venda. Retorna a Venda criada, ou 'null' se algo estiver inválido / sem estoque
    public Venda? RegistrarVenda(string cliente, List<ItemVenda> itens, EstoqueService estoque)
    {
        // 1. Checagem básica: não aceita cliente vazio nem carrinho sem itens
        if (string.IsNullOrWhiteSpace(cliente) || itens == null || itens.Count == 0)
        {
            return null;
        }

        // 2. PRIMEIRO LOOP (só validação): confere TODOS os itens ANTES de mexer em qualquer estoque!
        // Assim, se o 3º item não tiver estoque, a venda inteira é cancelada sem mexer nos 2 primeiros.
        foreach (var item in itens)
        {
            var produto = estoque.BuscarPorId(item.ProdutoId);

            // Se o produto não existe, quantidade <= 0 ou não tem estoque suficiente -> cancela
            if (produto == null || item.Quantidade <= 0 || produto.Estoque < item.Quantidade)
            {
                return null;
            }
        }

        // 3. SEGUNDO LOOP (agora é seguro!): dá baixa no estoque de cada produto vendido
        foreach (var item in itens)
        {
            var produto = estoque.BuscarPorId(item.ProdutoId)!;
            produto.BaixarEstoque(item.Quantidade);
        }
        // Salva o produtos.json UMA única vez depois de baixar todos os itens
        estoque.Salvar();

        // 4. Gera o próximo Id automático: se lista vazia começa em 1; senão pega o maior Id + 1
        int proximoId = _vendas.Count == 0 ? 1 : _vendas.Max(v => v.Id) + 1;

        // 5. Monta o objeto Venda preenchido (Total é calculado sozinho pelo Itens.Sum na classe Venda)
        var novaVenda = new Venda
        {
            Id = proximoId,
            Cliente = cliente,
            Data = DateTime.Now,
            Itens = itens
        };

        // 6. Guarda na lista da memória e grava o arquivo dados/vendas.json no disco
        _vendas.Add(novaVenda);
        JsonStorage.Salvar(CaminhoArquivo, _vendas);

        // 7. Devolve a venda pronta para o Program.cs imprimir o cupom
        return novaVenda;
    }
}
