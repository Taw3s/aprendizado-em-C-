namespace Aula08Json.Models;

// Para o System.Text.Json conseguir ler (Deserialize) e salvar (Serialize) fácil,
// usamos propriedades públicas com { get; set; }.
public class Despesa
{
    public string Descricao { get; set; } = "";
    public string Categoria { get; set; } = "";
    public decimal Valor { get; set; }
    public DateTime Data { get; set; } = DateTime.Now;
}
