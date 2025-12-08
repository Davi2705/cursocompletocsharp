using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{

    class Program
    {
        public double CalcularMedia(double nota1, double nota2, double nota3, out string conc)
        {
            double media = (nota1 + nota2 + nota3) / 3;
            conc = media >= 7 ? "aprovado" : "reprovado";
            return media;
        }
    }

    internal class ParametrosPorReferencia
    {
        public static void AlterarRef(ref int numero)
        {
            numero = numero + 1000; // É possível modificar o valor que é passado como parametro
        }

        public static void AlterarOut(out int numero1, out int numero2)
        {
            numero1 = 0;  // Necessário inicializar a variável 
            numero2 = 0;
            numero1 = numero1 + 15;
            numero2 = numero2 + 30;
        }

        public static void Executar()
        {
            int a = 3;
            AlterarRef(ref a);
            Console.WriteLine(a);

            Console.WriteLine();

            // int b = 2;
            AlterarOut(out int b, out int c); // A variável pode ser inicilizado na chamada
            Console.WriteLine(b);
            Console.WriteLine(c);

            Console.WriteLine();

            //Um bom exemplo é o método TryParse que é usado para converter um string num int.
            //Caso ele consiga converter a string sem problemas, este método põe o resultado na variável out e retorna true
            //, caso contrário, ele põe o número zero na variável out e retorna false.Um exemplo de uso típico desse método é o seguinte:
            Console.WriteLine("2º Exemplo!");
            string str = "100";
            if (int.TryParse(str, out int num))
            {
                Console.WriteLine("{0}", num + 1);
            }
            else
            {
                Console.WriteLine("A conversão falhou!");
            }

            Console.WriteLine();

            ///Outro exemplo que pode ajudar a compreender este conceito é o
            ///exemplo abaixo, onde temos uma função que serve para calcular a
            ///media de 3 notas de um aluno, e além de retornar a média deste aluno
            ///também nos "retorna" por meio de um out se este aluno está
            ///aprovado ou reprovado:

            Program text = new Program();
            String conceito;
            double mediaDoAluno = text.CalcularMedia(1.6, 9.4, 5.0, out conceito);
            Console.WriteLine("A media é " + mediaDoAluno + " e o aluno está " + conceito);

        }
    }
}
