namespace SistemaBanco.Models;

// Fase 1: represente uma movimentação no extrato (Data, Tipo, Valor, Descricao).
// Dica: DateTime.Now pega a data e hora atual automaticamente!
public class Transacao
{
    public DateTime Data { get; }
    public string Tipo { get; }
    public decimal Valor { get; }
    public string Descricao { get; }

    public Transacao(string tipo , decimal valor , string descricao)
    {
        Data = DateTime.Now;
        Tipo = tipo;
        Valor = valor;
        Descricao = descricao;
    }

    public string Formatar()
    {
       return $"[{Data:dd/MM HH:mm}] {Tipo}: {Valor:C} ({Descricao})";
    }
}
