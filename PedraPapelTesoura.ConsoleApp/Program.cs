using System.Runtime.CompilerServices;
using System.Security.Cryptography;

class Program
{
    static void Main()
    {

        while (true)
        {
            int jogadorEscolha = ObterEscolhaJogador();

            int computadorEscolha = ObterEscolhaComputador();

            CompararEscolhas(jogadorEscolha, computadorEscolha);

            Console.WriteLine("Deseja continuar? (s/N)");
            string? opcaoContinuar = Console.ReadLine()?.ToUpper();

            if (opcaoContinuar != "S")
                break;
        }
    }

    static int ObterEscolhaJogador()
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

    static int ObterEscolhaComputador()
    {
        int escolhaComputador = RandomNumberGenerator.GetInt32(1, 4);
        return escolhaComputador;
    }
    static void CompararEscolhas(int jogadorEscolha, int computadorEscolha)
    {
        const int ESCOLHA_PEDRA = 1;
        const int ESCOLHA_PAPEL = 2;
        const int ESCOLHA_TESOURA = 3;

        if (jogadorEscolha == computadorEscolha)
        {
            Console.WriteLine("--------------------------");
            Console.WriteLine("Empatou!");
            Console.WriteLine("--------------------------");
        }

        else if (jogadorEscolha == ESCOLHA_PEDRA)
        {
            Console.WriteLine("--------------------------");
            Console.Write("Pedra vs ");

            if (computadorEscolha == ESCOLHA_PAPEL)
            {
                Console.WriteLine("Papel");
                Console.WriteLine("O computador venceu!");
                Console.WriteLine("--------------------------");
            }
            else if (computadorEscolha == ESCOLHA_TESOURA)
            {
                Console.WriteLine("Tesoura");
                Console.WriteLine("Parabéns! Você venceu!");
                Console.WriteLine("--------------------------");
            }
        }

        else if (jogadorEscolha == ESCOLHA_PAPEL)
        {
            Console.WriteLine("--------------------------");
            Console.Write("Papel vs ");

            if (computadorEscolha == ESCOLHA_TESOURA)
            {
                Console.WriteLine("Tesoura");
                Console.WriteLine("O computador venceu!");
                Console.WriteLine("--------------------------");
            }
            else if (computadorEscolha == ESCOLHA_PEDRA)
            {
                Console.WriteLine("Pedra");
                Console.WriteLine("Parabéns! Você venceu!");
                Console.WriteLine("--------------------------");
            }
        }

        else if (jogadorEscolha == ESCOLHA_TESOURA)
        {
            Console.WriteLine("--------------------------");
            Console.Write("Tesoura vs ");

            if (computadorEscolha == ESCOLHA_PEDRA)
            {
                Console.WriteLine("Pedra");
                Console.WriteLine("O computador venceu!");
                Console.WriteLine("--------------------------");
            }
            else if (computadorEscolha == ESCOLHA_PAPEL)
            {
                Console.WriteLine("Papel");
                Console.WriteLine("Parabéns! Você venceu!");
                Console.WriteLine("--------------------------");
            }
        }
    }

}

