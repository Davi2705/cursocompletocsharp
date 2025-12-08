using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturasDeControle
{
    internal class UsandoBreak
    {
        public static void Executar()
        {
            Random random = new Random();
            int numero = random.Next(1, 11);

            Console.WriteLine("O Numero que quremos é {0}", numero);

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine("{0} É o numero que queremos ?", i);
                if (i == numero)
                {
                    Console.WriteLine("Sim!");
                    break;
                }
                else
                {
                    Console.WriteLine("Não!");
                }
            }
            Console.WriteLine("Fim!");

        }
    }
}
