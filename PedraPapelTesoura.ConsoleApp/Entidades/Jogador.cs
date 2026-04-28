using System;

namespace PedraPapelTesoura.ConsoleApp.Entidades;

public static class Jogador
{
    public static int ObterEscolhaJogador()
    {
        int jogadorEscolha;

        do
        {
            Console.Clear();
            Console.WriteLine("--------------------------");
            Console.WriteLine("Pedra, Papel, Tesoura");
            Console.WriteLine("--------------------------");
            Console.WriteLine("1- Pedra");
            Console.WriteLine("2- Papel");
            Console.WriteLine("3- Tesoura");
            Console.WriteLine("--------------------------");

            Console.Write("Digite uma opção válida: ");
            string? strEscolherJogador = Console.ReadLine();

            if (strEscolherJogador != "1" || strEscolherJogador != "2" || strEscolherJogador != "3")
            {
                jogadorEscolha = Convert.ToInt32(strEscolherJogador);
                break;
            }

        } while (true);

        return jogadorEscolha;
    }

}
