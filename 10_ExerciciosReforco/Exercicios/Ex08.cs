namespace ExerciciosReforco.Exercicios;

/*
 * EXERCÍCIO 08 — POO Parte 2 (Interação entre 2 Objetos — Mini Batalha RPG!)
 *
 * O QUE FAZER:
 * 1. Crie uma classe 'Personagem' aqui embaixo:
 *    - Propriedades:
 *      public string Nome { get; }
 *      public int Vida { get; private set; }
 *      public int Ataque { get; }
 *    - Construtor: public Personagem(string nome, int vida, int ataque)
 *    - Métodos:
 *      public bool EstaVivo() => Vida > 0;
 *      public void ReceberDano(int dano)
 *        -> se dano <= 0 ignore; subtrai da Vida sem deixar ficar menor que 0!
 *      public void Atacar(Personagem inimigo)
 *        -> chama inimigo.ReceberDano(Ataque) e imprime quem bateu em quem e a vida restante!
 *
 * 2. No Executar(): crie 2 personagens (ex: "Guerreiro" e "Dragão") e faça um loop while
 *    enquanto os dois estiverem vivos, trocando ataques até um vencer e anunciar o campeão!
 */
public static class Ex08
{
    public static void Executar()
    {
        Console.WriteLine("Ex08 ainda não implementado!");
    }
}
