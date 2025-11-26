using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos
{
    internal class Interpolacao
    {
        public static void Executar()
        {
            string nome = "Notebook Gamer";
            string marca = "Dell";
            double preco = 5800.00;

            // Concatenação 
            Console.WriteLine("o " + nome + " da marca "
                + marca + " custa " + preco + ".");

            //Interpolação 
            Console.WriteLine("O {0} da marca {1} custa {2}.", nome, marca, preco);

            //Outra auternativa 
            Console.WriteLine($"A marca {marca} é legal");
            Console.WriteLine($"1 + 1 = {1 + 1}!");
        }
    }
}
