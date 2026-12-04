using System.Text.Json;   // Biblioteca nativa do .NET para converter Objetos <-> JSON
using Aula08Json.Models;  // Importa a pasta Models (onde está a classe Despesa)

// Nome do arquivo que será criado/lido no disco para salvar seus gastos
string caminhoArquivo = "despesas.json";

// =========================================================================
// BLOCO 1: INICIALIZAÇÃO (DO DISCO -> PARA A MEMÓRIA RAM)
// Ao abrir o programa, tenta ler o arquivo "despesas.json".
// Se for a 1ª vez (arquivo ainda não existe), começa com uma lista vazia [].
// =========================================================================
List<Despesa> despesas = CarregarDespesas(caminhoArquivo);
Console.WriteLine($"=== CONTROLE DE DESPESAS ({despesas.Count} carregadas) ===");

// =========================================================================
// BLOCO 2: LOOP PRINCIPAL DO MENU
// Fica rodando até o usuário escolher a opção 4 (return;).
// =========================================================================
while (true)
{
    Console.WriteLine("\n=== OPÇÕES ===");
    Console.WriteLine("1 - Adicionar Despesa");
    Console.WriteLine("2 - Listar Despesas");
    Console.WriteLine("3 - Resumo por Categoria");
    Console.WriteLine("4 - Sair");
    Console.Write("Digite sua opção: ");

    // Valida se o usuário digitou um número inteiro válido
    if (!int.TryParse(Console.ReadLine(), out int opcao))
    {
        Console.WriteLine("Opção inválida!");
        continue;
    }

    switch (opcao)
    {
        // -----------------------------------------------------------------
        // OPÇÃO 1: LÊ OS DADOS, ADICIONA NA LISTA E GRAVA NO ARQUIVO JSON
        // -----------------------------------------------------------------
        case 1:
            Console.Write("Descrição: ");
            // '?.' evita erro se ReadLine vier null; '?? ""' troca null por texto vazio
            string descricao = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Categoria: ");
            string categoria = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Valor: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal valor) || valor <= 0)
            {
                Console.WriteLine("Valor inválido!");
                break;
            }

            // Cria um objeto Despesa (a propriedade Data já é preenchida sozinha com DateTime.Now)
            Despesa nova = new Despesa
            {
                Descricao = descricao,
                Categoria = categoria,
                Valor = valor
            };

            // 1º guarda na memória (List) | 2º salva no disco (despesas.json)
            despesas.Add(nova);
            SalvarDespesas(caminhoArquivo, despesas);

            Console.WriteLine("Despesa salva com sucesso!");
            break;

        // -----------------------------------------------------------------
        // OPÇÃO 2: PERCORRE A LISTA NA MEMÓRIA E IMPRIME CADA DESPESA
        // -----------------------------------------------------------------
        case 2:
            if (despesas.Count == 0)
            {
                Console.WriteLine("Nenhuma despesa cadastrada!");
                break;
            }

            foreach (Despesa d in despesas)
            {
                Console.WriteLine($"[{d.Data:dd/MM/yyyy}] {d.Descricao} ({d.Categoria}) - {d.Valor:C}");
            }
            break;

        // -----------------------------------------------------------------
        // OPÇÃO 3: LINQ GroupBy + Sum (AGRUPA POR CATEGORIA E SOMA OS VALORES)
        // -----------------------------------------------------------------
        case 3:
            if (despesas.Count == 0)
            {
                Console.WriteLine("Nenhuma despesa cadastrada!");
                break;
            }

            // Cria "caixinhas" separadas por Categoria (ex: Alimentação, Transporte)
            var resumo = despesas.GroupBy(d => d.Categoria);
            foreach (var r in resumo)
            {
                // r.Key = nome da categoria | r.Sum(...) = soma dos valores dentro daquela caixinha
                Console.WriteLine($"Categoria {r.Key}: {r.Sum(d => d.Valor):C}");
            }
            break;

        // -----------------------------------------------------------------
        // OPÇÃO 4: ENCERRA O PROGRAMA
        // -----------------------------------------------------------------
        case 4:
            Console.WriteLine("Saindo do programa...");
            return;

        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
}

// =========================================================================
// BLOCO 3: SALVAR NO DISCO (MEMÓRIA RAM -> ARQUIVO JSON)
// =========================================================================
void SalvarDespesas(string caminho, List<Despesa> lista)
{
    // Opção estética: deixa o JSON quebrado em várias linhas fáceis de ler
    var opcoes = new JsonSerializerOptions { WriteIndented = true };

    // Serializar = traduzir a List<Despesa> para um texto em formato JSON
    string json = JsonSerializer.Serialize(lista, opcoes);

    // Cria (ou sobrescreve) o arquivo despesas.json no disco com esse texto
    File.WriteAllText(caminho, json);
}

// =========================================================================
// BLOCO 4: CARREGAR DO DISCO (ARQUIVO JSON -> MEMÓRIA RAM)
// =========================================================================
List<Despesa> CarregarDespesas(string caminho)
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

