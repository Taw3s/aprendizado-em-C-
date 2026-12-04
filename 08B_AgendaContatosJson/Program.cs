using System.Text.Json;
using AgendaContatosJson.Models;

string caminhoArquivo = "contatos.json";

// Leia o ENUNCIADO.md e construa a Agenda de Contatos aqui do zero!
List<Contatos> contatos = CarregarContatos(caminho);












List<Contato> CarregarContatos(string caminho)
{
    // Se o arquivo ainda não existe (1ª vez rodando), começa com lista vazia
    if (!File.Exists(caminho)) return [];

    // try/catch protege o programa caso o arquivo esteja corrompido ou ilegível
    try
    {
        // Lê todo o texto salvo dentro do despesas.json
        string json = File.ReadAllText(caminho);

        // Desserializar = traduzir o texto JSON de volta para List<Despesa>
        // '?? []' garante que nunca retorne null mesmo se o arquivo estiver vazio
        return JsonSerializer.Deserialize<List<Despesa>>(json) ?? [];
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro ao ler arquivo: {ex.Message}");
        return [];
    }
}


Console.WriteLine("Hello, World!");antesd