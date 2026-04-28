using PedraPapelTesoura.ConsoleApp.Entidades;

namespace PedraPapelTesoura.ConsoleApp;

class Program
{
    static void Main()
    {

        while (true)
        {
            int jogadorEscolha = Jogador.ObterEscolhaJogador();

            int computadorEscolha = Computador.ObterEscolhaComputador();

            Jogo.CompararEscolhas(jogadorEscolha, computadorEscolha);

            Console.WriteLine("Deseja continuar? (s/N)");
            string? opcaoContinuar = Console.ReadLine()?.ToUpper();

            if (opcaoContinuar != "S")
                break;
        }
    }



}

