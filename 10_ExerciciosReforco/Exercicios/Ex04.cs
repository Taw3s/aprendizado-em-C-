namespace ExerciciosReforco.Exercicios;

/*
 * EXERCÍCIO 04 — Loops (while, for, break, continue) — Jogo de Adivinhação
 *
 * O QUE FAZER:
 * 1. Sorteie um número secreto de 1 a 50:
 *    int secreto = Random.Shared.Next(1, 51);
 * 2. O jogador tem no máximo 7 tentativas (use for ou while com contador).
 * 3. A cada tentativa:
 *    - Leia o palpite (se inválido ou fora de 1..50, avise e use continue sem gastar tentativa, ou valide num while).
 *    - Se acertar: dê parabéns mostrando em quantas tentativas acertou e saia com break!
 *    - Se for menor que secreto: avise "Tente um número MAIOR!"
 *    - Se for maior que secreto: avise "Tente um número MENOR!"
 * 4. Se acabarem as 7 tentativas sem acertar, revele qual era o número secreto.
 */
public static class Ex04
{
    public static void Executar()
    {
        int secreto = Random.Shared.Next(1, 51);

        int cont = 0;

        while (cont < 7)
        {
            Console.WriteLine("Faça a sua tentativa:");
            int tentativa;

            while (!int.TryParse(Console.ReadLine(), out tentativa) || tentativa < 1 || tentativa > 50)
            {
                Console.WriteLine("Inválido! Digite um número entre 1 e 50: ");
            }
            if (tentativa == secreto)
            {
                cont++;
                Console.WriteLine($"Parabens meu cuiudo , vc acertou em {cont} tentativas!");
                return;
            }
            else if (tentativa < secreto)
            {
                Console.WriteLine("Tente um pouco maior!");
                cont++;
            }
            else if (tentativa > secreto)
            {
                Console.WriteLine("Tente um pouco menor!");
                cont++;
            }

        }
        Console.WriteLine($"O numero secreto era {secreto}");
    }
}
