using System.Runtime.CompilerServices;
using System.Security.Cryptography;

const int ESCOLHA_PEDRA = 1;
const int ESCOLHA_PAPEL = 2;
const int ESCOLHA_TESOURA = 3;

while (true)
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

        Console.WriteLine("Digite uma opção válida: ");
        string? strEscolherJogador = Console.ReadLine();

        if (strEscolherJogador != "1" || strEscolherJogador != "2" || strEscolherJogador != "3")
        {
            jogadorEscolha = Convert.ToInt32(strEscolherJogador);
            break;
        }

    } while (true);

    int computadorEscolha = RandomNumberGenerator.GetInt32(1, 4);

    if (jogadorEscolha == computadorEscolha)
    {
        Console.WriteLine("Empatou!");
    }

    else if (jogadorEscolha == ESCOLHA_PEDRA)
    {
        Console.Write("Pedra vs ");

        if (computadorEscolha == ESCOLHA_PAPEL)
        {
            Console.WriteLine("Papel");
            Console.WriteLine("O computador venceu!");
        }
        else if (computadorEscolha == ESCOLHA_TESOURA)
        {
            Console.WriteLine("Tesoura");
            Console.WriteLine("Parabéns! Você venceu!");
        }
    }

    else if (jogadorEscolha == ESCOLHA_PAPEL)
    {
        Console.Write("Papel vs ");

        if (computadorEscolha == ESCOLHA_TESOURA)
        {
            Console.WriteLine("Tesoura");
            Console.WriteLine("O computador venceu!");
        }
        else if (computadorEscolha == ESCOLHA_PEDRA)
        {
            Console.WriteLine("Pedra");
            Console.WriteLine("Parabéns! Você venceu!");
        }
    }

    else if (jogadorEscolha == ESCOLHA_TESOURA)
    {
        Console.Write("Tesoura vs ");

        if (computadorEscolha == ESCOLHA_PEDRA)
        {
            Console.WriteLine("Pedra");
            Console.WriteLine("O computador venceu!");
        }
        else if (computadorEscolha == ESCOLHA_PAPEL)
        {
            Console.WriteLine("Papel");
            Console.WriteLine("Parabéns! Você venceu!");
        }
    }

    Console.WriteLine("Deseja continuar? (s/N)");
    string? opcaoContinuar = Console.ReadLine()?.ToUpper();

    if (opcaoContinuar != "S")
        break;
}
