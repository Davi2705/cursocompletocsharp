namespace ExerNumPrim
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Exercício teste de numeros primos

            // Variável 
            int operacao;

            // Entrada de dados
            Console.Write("Informe o numero que deseja saber se é primo: ");
            int num = int.Parse(Console.ReadLine());

            if (num > 0 && num % 2 == 0 || num % num == 1)
            {
                Console.WriteLine("O Numero é primo!");
            }else
            {
                Console.WriteLine("O numero não é primo!");
            }
           
        }
    }
}
