using System;

namespace CursoCSharp.MetodosEFuncoes
{
    class ExemploLambda
    {
        public static void Executar()
        {
            // Sem parametros 
            Action algoNoConsole = () =>
            {
                Console.WriteLine("Lambda com c#!");
            };

            algoNoConsole();

            // Apenas um tipo de retorno e função não possui parametros 
            Func<int> JogadarDado = () =>
            {
                Random random = new Random();
                return random.Next(1, 7);
            };

            Console.WriteLine(JogadarDado());

            // Dois parametros, o ultimo é o time de retorno 
            Func<int, string> conversorHex = numero => numero.ToString("X");
            Console.WriteLine(conversorHex(1234));

            // // Quatro parametros, o ultimo é o time de retorno 
            Func<int, int, int, string> formatarData = (dia, mes, ano) =>
                String.Format("{0:D2}/{1:D2}/{2:D4}", dia, mes, ano);
            Console.WriteLine(formatarData(1, 1, 2019));
        }
    }
}
