using System.Text.Json;
using GestorFinanceiro.Models;

namespace GestorFinanceiro.Services;

// Passo 2: JSON (Salvar/Carregar) + CRUD + LINQ (CalcularSaldo, Top3MaioresDespesas, ExibirResumoDespesasPorCategoria)
public class FinanceiroService
{
    public static void Salvar<T>(string caminho, List<T> dados)
    {
        try
        {
            string? pasta = Path.GetDirectoryName(caminho);
            if (!string.IsNullOrEmpty(pasta))
            {
                Directory.CreateDirectory(pasta);
            }

            var opcoes = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(dados, opcoes);
            File.WriteAllText(caminho, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao salvar arquivo: {ex.Message}");
        }
    }
    public static List<T> Carregar<T>(string caminho)
    {
        try
        {
            if (!File.Exists(caminho))
            {
                return new List<T>();
            }

            string json = File.ReadAllText(caminho);
            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao ler arquivo: {ex.Message}");
            return new List<T>();
        }
    }
    private readonly string _caminho = "lancamentos.json";
    private List<Lancamento> _lancamentos;
    public FinanceiroService() { _lancamentos = Carregar<Lancamento>(_caminho); }

    public List<Lancamento> ObterTodos()
    {
        return _lancamentos;
    }

    public Lancamento Adicionar(string descricao, string categoria, string tipo, decimal valor)
    {
        int novoId = _lancamentos.Count == 0 ? 1 : _lancamentos.Max(l => l.Id) + 1;

        Salvar(_caminho, _lancamentos);
    }
    public bool RemoverPorId(int id)
    {

        Lancamento? alvo = _lancamentos.FirstOrDefault(i = i.Id == id):
            if (alvo == null) return false;

        _lancamentos.Remove(alvo);
        Salvar(_caminho, _lancamentos);
        return true;
    }
    public decimal CalcularSaldo()
    {
        decimal receitas = _lancamentos.Where(i => i.Tipo == "Receita").Sum(i => i.Valor);

        decimal despesas = _lancamentos.Where(i => i.Tipo == "Despesa").Sum(i => i.Valor);

        return receitas - despesas;
    }
    public List<Lancamento> Top3MaioresDespesas()
    {
        return _lancamentos
        .Where(i => i.Tipo == "Despesa")
        .OrderByDescending(i => i.Valor)
        .Take(3)
        .ToList();
    }
    public void ExibirResumoDespesasPorCategoria()
    {

    }
}
