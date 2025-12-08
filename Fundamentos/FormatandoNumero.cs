using System;
using System.Globalization;

namespace CursoCSharp.Fundamentos
{
    class FormatandoNumero
    {
        public static void Executar()
        {
            double valor = 15.175;
            // Separador de casas decimais
            Console.WriteLine(valor.ToString("F1"));
            // Formatando valor para moeda 
            Console.WriteLine(valor.ToString("C"));
            // Acrescentando porcentagem a formatação 
            Console.WriteLine(valor.ToString("P"));
            // Outra forma de separar casas decimais
            Console.WriteLine(valor.ToString("#.##"));

            // Formatação de pontuação de diferentes países

            CultureInfo culture = new CultureInfo("en-US");
            Console.WriteLine(valor.ToString("C3", culture));

            // Acrescentar números a esquerda para completar a quantidade de caractéries necessárias
            int inteiro = 256;
            Console.WriteLine(inteiro.ToString("D10"));
        }
    }
}
