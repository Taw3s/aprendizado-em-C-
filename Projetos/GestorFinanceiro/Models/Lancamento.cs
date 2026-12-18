namespace GestorFinanceiro.Models;

// Passo 1: Id, Descricao, Categoria, Tipo ("Receita" ou "Despesa"), Valor, Data + método Formatar()
public class Lancamento
{
    public int ID { get; set; }
    public string Descricao { get; set; } = "";
    public string Categoria { get; set; } = "";
    public string Tipo { get; set; } = "";
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
    public string Formatar()
    {
        string sinal = Tipo == "Receita" ? "+" : "-";
        return $"#{Id} [{Data:dd/MM}] {sinal}{Valor:C} | {Descricao} ({Categoria})";
    }
}
