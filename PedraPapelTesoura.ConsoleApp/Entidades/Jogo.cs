namespace PedraPapelTesoura.ConsoleApp.Entidades;

public static class PedraPapelTesoura
{
    public static void CompararEscolhas(int jogadorEscolha, int computadorEscolha)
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
