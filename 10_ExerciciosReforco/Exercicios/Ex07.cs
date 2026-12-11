namespace ExerciciosReforco.Exercicios;

/*
 * EXERCÍCIO 07 — POO Parte 1 (Classe, Construtor e private set)
 *
 * O QUE FAZER:
 * 1. Crie uma classe 'Carro' (pode ser aqui embaixo no mesmo arquivo!):
 *    - Propriedades:
 *      public string Modelo { get; }
 *      public int VelocidadeMaxima { get; }
 *      public int VelocidadeAtual { get; private set; }
 *    - Construtor: public Carro(string modelo, int velocidadeMaxima) (começa VelocidadeAtual = 0)
 *    - Métodos:
 *      public void Acelerar(int incremento)
 *        -> se incremento <= 0, ignore!
 *        -> soma em VelocidadeAtual, mas NÃO deixe passar de VelocidadeMaxima!
 *      public void Frear(int decremento)
 *        -> se decremento <= 0, ignore!
 *        -> subtrai de VelocidadeAtual, mas NÃO deixe ficar abaixo de 0!
 *      public void ExibirPainel()
 *        -> imprime: "{Modelo}: {VelocidadeAtual} / {VelocidadeMaxima} km/h"
 *
 * 2. No Executar(): crie um Carro (ex: "Civic", 200), acelere, tente acelerar além de 200,
 *    tente acelerar -50, freie além de 0 e mostre o painel a cada passo!
 */


public static class Carro
{
    public static string Modelo { get; }
    public static int VelocidadeMaxima { get; }
    public static int VelocidadeAtual { get; private set; }
    
    public Carro(string Modelo , int VelocidadeMaxima, int VelocidadeAtual){
        
    }
}
public static class Ex07
{
    public static void Executar()
    {
        Console.WriteLine("Ex07 ainda não implementado!");
    }
}
