using System;

namespace ExcecoesErros
{

    public class ContaCorrente
    {
        private int Agencia;
        private int Numero;
        public static double TaxaOperacao { get; private set; }
        public static int TotalContasCriadas { get; private set; }

        public ContaCorrente(int agencia, int numero)
        {
            Agencia = agencia;
            Numero = numero;

            /*
            if (TotalContasCriadas == 0)
            {
                TaxaOperacao = 30;

                TotalContasCriadas++;
            }else if (TotalContasCriadas > 0) {

                TaxaOperacao = 30 / (TotalContasCriadas + 1);

                TotalContasCriadas++;

            }
            */

            try
            {
                TotalContasCriadas++;
                TaxaOperacao = 30 / TotalContasCriadas;
                Console.WriteLine("O resultado é: " + TaxaOperacao);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Não podemos dividir por 0!");
            }

        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            ContaCorrente conta = new ContaCorrente(9999, 123456);
            ContaCorrente conta2 = new ContaCorrente(8888, 654321);
            ContaCorrente conta3 = new ContaCorrente(8888, 654321);

            /*
            Console.WriteLine(ContaCorrente.TotalContasCriadas);
            Console.WriteLine(ContaCorrente.TaxaOperacao);
            Console.WriteLine();
            */
        }
    }
}
