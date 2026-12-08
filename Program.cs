using rpgJogo;
using rpgValidacaoInput;

namespace MainProgram;

public class Program{
    public static void Main(string[] args)
    {
        bool jogarNovamente;

        do
        {
            new Jogo().Iniciar();

            Console.WriteLine("Deseja jogar novamente?");
            Console.WriteLine("[1] Sim");
            Console.WriteLine("[0] Não");

            jogarNovamente = new ValidacaoInput().OpcaoValidada(1) == 1;
        } while(jogarNovamente);
    }
}