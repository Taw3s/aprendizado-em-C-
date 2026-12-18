using Agenda;

var tarefas = new TarefaService();
tarefas.Adicionar(new Tarefa { Descricao = "Estudar C#", Concluida = true });
tarefas.Adicionar(new Tarefa { Descricao = "Fazer exercicios", Concluida = false });
tarefas.Adicionar(new Tarefa { Descricao = "Enviar no github", Concluida = false });

foreach (var t in tarefas.ListarPendentes())
{
    Console.WriteLine($"\n Tarefas pendentes: {t.Descricao}");
}