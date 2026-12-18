using System.Text.Json;
using AgendaContatosJson.Models;

string caminhoArquivo = "contatos.json";

List<Contato> contatos = CarregarContatos(caminhoArquivo);
Console.WriteLine($"=== AGENDA DE CONTATOS ({contatos.Count} carregados) ===");

while (true)
{
    Console.WriteLine("\n=== MENU DE OPÇÕES ===");
    Console.WriteLine("1 - Adicionar Contato");
    Console.WriteLine("2 - Listar Contatos");
    Console.WriteLine("3 - Buscar Por Nome");
    Console.WriteLine("4 - Remover Contato");
    Console.WriteLine("5 - Sair");
    Console.Write("Digite sua opção: ");

    if (!int.TryParse(Console.ReadLine(), out int opcao) || opcao < 1 || opcao > 5)
    {
        Console.WriteLine("Opção inválida! Tente novamente.");
        continue;
    }

    switch (opcao)
    {
        case 1:
            Console.Write("Nome: ");
            string nome = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(nome))
            {
                Console.WriteLine("Por favor, digite um nome!");
                break;
            }

            Console.Write("Telefone: ");
            string telefone = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(telefone))
            {
                Console.WriteLine("Por favor, digite um número de telefone!");
                break;
            }

            Console.Write("Email: ");
            string email = Console.ReadLine()?.Trim() ?? "";

            int proximoId = contatos.Count == 0 ? 1 : contatos.Max(c => c.Id) + 1;

            Contato novoContato = new Contato
            {
                Id = proximoId,
                Nome = nome,
                Telefone = telefone,
                Email = email
            };

            contatos.Add(novoContato);
            SalvarContatos(caminhoArquivo, contatos);
            Console.WriteLine($"Contato #{novoContato.Id} salvo com sucesso!");
            break;

        case 2:
            if (contatos.Count == 0)
            {
                Console.WriteLine("Nenhum contato cadastrado.");
                break;
            }

            foreach (var i in contatos)
            {
                Console.WriteLine($"#{i.Id} - {i.Nome} | Tel: {i.Telefone} | Email: {i.Email}");
            }
            break;

        case 3:
            Console.Write("Digite o nome do contato que deseja buscar: ");
            string busca = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(busca))
            {
                Console.WriteLine("Busca inválida, tente novamente.");
                break;
            }

            var resultados = contatos
                .Where(c => c.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (resultados.Count == 0)
            {
                Console.WriteLine("Nenhum contato encontrado.");
            }
            else
            {
                Console.WriteLine($"Resultados encontrados: {resultados.Count}");
                foreach (var r in resultados)
                {
                    Console.WriteLine($"#{r.Id} - {r.Nome} | Tel: {r.Telefone} | Email: {r.Email}");
                }
            }
            break;

        case 4:
            Console.Write("Digite o Id do contato que deseja remover: ");
            if (!int.TryParse(Console.ReadLine(), out int idRemover))
            {
                Console.WriteLine("Id inválido!");
                break;
            }

            Contato? alvo = contatos.FirstOrDefault(c => c.Id == idRemover);
            if (alvo == null)
            {
                Console.WriteLine("Contato não encontrado!");
            }
            else
            {
                contatos.Remove(alvo);
                SalvarContatos(caminhoArquivo, contatos);
                Console.WriteLine("Contato removido com sucesso!");
            }
            break;

        case 5:
            Console.WriteLine("Saindo da agenda...");
            return;
    }
}

void SalvarContatos(string caminho, List<Contato> lista)
{
    var opcoes = new JsonSerializerOptions { WriteIndented = true };
    string json = JsonSerializer.Serialize(lista, opcoes);
    File.WriteAllText(caminho, json);
}

List<Contato> CarregarContatos(string caminho)
{
    if (!File.Exists(caminho)) return [];

    try
    {
        string json = File.ReadAllText(caminho);
        return JsonSerializer.Deserialize<List<Contato>>(json) ?? [];
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro ao ler arquivo: {ex.Message}");
        return [];
    }
}
