using System.Threading.Channels;

namespace ProgramaEstudante
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 10 estudantes 
            // Idade dos estudantes 
            // exibir o estunte mais velho e o mais novo 

            int quantidadeEstudantes = 3;
            string[] estudantes = new string[quantidadeEstudantes];
            int[] idade = new int[quantidadeEstudantes];

            for (int i = 0; i < estudantes.Length; i++)
            {
                Console.WriteLine("Digite o nome dos estudantes");
                estudantes[i] = Console.ReadLine();

                Console.WriteLine("Didite a idade: ");
                idade[i] = int.Parse(Console.ReadLine());
            }

            int maisVelho = idade[0];
            int maisNovo = idade[0];
            string nomeMaisVelho = estudantes[0];
            string nomeMaisNovo = estudantes[0];

            for (int i = 1; i < quantidadeEstudantes; i++)
            {
                if (idade[i] > maisVelho)
                {
                    maisVelho = idade[i];
                    nomeMaisVelho = estudantes[i];
                }
                if (idade[i] < maisNovo)
                {
                    maisNovo = idade[i];
                    nomeMaisNovo = estudantes[i];
                }
            }

            Console.WriteLine($"\nEstudante mais Velho: {nomeMaisNovo}, {maisVelho} anos");
            Console.WriteLine($"\nEstudante mais novo: {nomeMaisNovo}, {maisNovo} anos");
        }
    }
}
