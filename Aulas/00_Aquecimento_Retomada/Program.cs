using System.Text.Json;

string caminho = "tarefas.json";

// =========================================================================
// AQUECIMENTO RELÂMPAGO — MINI LISTA DE TAREFAS (To-Do List em 1 arquivo!)
// Tente fazer de cabeça primeiro; se travar, consulte a pasta Colinhas/!
// =========================================================================

// PASSO 1: Carregue List<Tarefa> tarefas = Carregar(caminho);

// PASSO 2: Crie um menu em while (true) com 5 opções:
//   1 - Adicionar tarefa (lê Título não vazio, gera Id automático, Concluida = false, adiciona e SALVA)
//   2 - Listar tarefas (mostra [X] se Concluida ou [ ] se pendente, ex: "#1 [ ] Estudar C#")
//   3 - Concluir tarefa (pede o Id, acha com LINQ FirstOrDefault, marca Concluida = true e SALVA)
//   4 - Resumo (LINQ Count: quantas concluídas e quantas pendentes!)
//   5 - Sair (return;)

// PASSO 3: Implemente as 2 funções lá embaixo:
//   void Salvar(string caminho, List<Tarefa> lista)
//   List<Tarefa> Carregar(string caminho)   <-- com File.Exists + try/catch!

// PASSO 4: Crie a classe Tarefa lá no final do arquivo:
//   public class Tarefa
//   {
//       public int Id { get; set; }
//       public string Titulo { get; set; } = "";
//       public bool Concluida { get; set; }
//   }
List<Tarefa> tarefas = Carregar(caminho);

while (true) {
    Console.WriteLine("---Menu---");
    Console.WriteLine("1-Adicionar tarefa");
    Console.WriteLine("2-Listar tarefas");
    Console.WriteLine("3-Concluir tarefa");
    Console.WriteLine("4-Resumo");
    Console.WriteLine("5-Sair");
    
    if(!int.TryParse(Console.ReadLine(), out int opcao) || opcao <= 0 || opcao > 5)
    {
        Console.Write("Opcao Invalida");
        continue;
    }

    switch (opcao)
    {
        case 1:
        string titulo = "";
        while (string.IsNullOrWhiteSpace(titulo))
        {
        Console.Write("Digite o título da tarefa: ");
        titulo = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(titulo))
            Console.WriteLine("O título não pode ser vazio!");
        }

        //condição ? valor_se_verdadeiro : valor_se_falso;

        int novoId = tarefas.Count() == 0 ? 1 : tarefas.Max(t => t.Id) + 1;
        //se novo id for igual a 0 , recebe 1 , se nao for igual a 0 , soma o id atual +1
        
        Tarefa novaTarefa = new Tarefa
        {
            Id = novoId,
            Titulo = titulo,
            Concluida = false
        };

        tarefas.Add(novaTarefa);
        Salvar(caminho, tarefas);
        Console.WriteLine("Tarefa adicionada!");
        break;
        
        case 2:
          if(tarefas.Count == 0)
            {
                Console.WriteLine("Nenhuma tarefa cadastrada.");
                break;
            }
            foreach (var tarefa in tarefas)
            {
                string status = tarefa.Concluida ? "[X]" : "[]";
                Console.WriteLine($"{status} #" + tarefa.Id + "" + tarefa.Titulo);
            }
            break;

        case 3:
            Console.Write("Digite o ID");
            if(!int.TryParse(Console.ReadLine(), out int resposta) || resposta <= 0)
            {
                Console.Write("ID invalido");
                continue;
            }
            foreach (var i in tarefas)
            {
                Tarefa? tarefaEncontrada = tarefas.FirstOrDefault(t => t.Id == resposta);
                if(tarefaEncontrada != null)
                {
                    tarefaEncontrada.Concluida = true;
                    Salvar(caminho, tarefas);
                    Console.WriteLine("Tarefa concluida!");
                }
                else
                {
                    Console.WriteLine("Tarefa nao encontrada!");
                }

                
            }
            break;

        case 4:

            int concluidas = tarefas.Count(t => t.Concluida);
            int pendentes = tarefas.Count(t => !t.Concluida);
            Console.WriteLine($"Concluídas: {concluidas} | Pendentes: {pendentes}");
            break;

        case 5:

            Console.WriteLine("Até logo!");
            return;
    }
    


    
}

void Salvar(string caminho, List<Tarefa> lista)
{
    string json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true});
    File.WriteAllText(caminho, json);
    

    List<Tarefa> Carregar(string caminho)
        {
        if(!File.Exists(caminho))
        {
            return new List<Tarefa>();
        }
    }
}

public class Tarefa 
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public bool Concluida { get; set; }
}