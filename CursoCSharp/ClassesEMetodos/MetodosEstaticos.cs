using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    class MetodosEstaticos
    {
        public class CalculadoraEstatica
        {
            // O método statico siquinifica que o metodo não pertence
            // mais ao objeto e passa a pertencer a classe
            public int Somar(int a, int b) // Metodo de instancia!!!
            {
                return a + b;
            }

            public static int Multiblicar(int a, int b) // Metodo de classe ou metodo estático!!!
            {
                return a * b;
            }
        }

        public static void Executar()
        {
            // O Metodo estático não pode ser instanciado 
            var resultado = CalculadoraEstatica.Multiblicar(2, 2);
            Console.WriteLine("Resultado: {0}", resultado);

            // O Metodo não é estatico tem que ser instanciado 
            CalculadoraEstatica calc = new CalculadoraEstatica();
            Console.WriteLine(calc.Somar(2,2));

            // O metodo estático possui somente uma única cópia dos seu atributos 
        }
    }
}
