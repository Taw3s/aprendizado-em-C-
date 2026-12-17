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
public class Personagem
{
    public string Nome { get; }
    public int Vida { get; private set; }
    public int Ataque { get; }

    public Personagem(string nome, int vida, int ataque)
    {
        Nome = nome;
        Vida = vida;
        Ataque = ataque;
    }

    public bool EstaVivo() => Vida > 0;

    public void ReceberDano(int dano)
    {
        if (dano <= 0) return;

        Vida -= dano;

        if (Vida < 0)
            Vida = 0;

    }

    public void Atacar(Personagem inimigo)
    {
        inimigo.ReceberDano(Ataque);
        Console.WriteLine($"{Nome} atacou {inimigo.Nome} (-{Ataque} HP)! Vida de {inimigo.Nome}: {inimigo.Vida}");
    }


}
public static class Ex08
{
    public static void Executar()
    {
        Personagem heroi = new Personagem("Guerreiro", 100, 25);
        Personagem dragao = new Personagem("Dragão", 120, 18);

        while (heroi.EstaVivo() && dragao.EstaVivo())
        {
            heroi.Atacar(dragao);
            if (!dragao.EstaVivo()) break;

            dragao.Atacar(heroi);
        }

        string campeao = heroi.EstaVivo() ? heroi.Nome : dragao.Nome;
        Console.WriteLine($"\nCampeão: {campeao}!");
    }
}
