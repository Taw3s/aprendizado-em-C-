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
