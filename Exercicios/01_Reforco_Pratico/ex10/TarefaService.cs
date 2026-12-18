namespace Agenda;

public class TarefaService
{
    private List<Tarefa> _tarefas = new();

    public void Adicionar(Tarefa tarefa)
    {
        _tarefas.Add(tarefa);
    }

    public List<Tarefa> ListarPendentes()
    {
        List<Tarefa> pendentes = new();

        foreach (Tarefa t in _tarefas)
        {
            if (!t.Concluida)
            {
                pendentes.Add(t);
            }
        }

        return pendentes;
    }


    public List<Tarefa> ListarTarefas()
    {
        return _tarefas;
    }
}
