using System.Runtime.CompilerServices;

const int ESCOLHA_PEDRA = 1;
const int ESCOLHA_PAPEL = 2;
const int ESCOLHA_TESOURA = 3;
int escolherJogador;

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
        escolherJogador = Convert.ToInt32(strEscolherJogador);
        break;
    }

} while (true);

Console.WriteLine(escolherJogador);
Console.ReadLine();

