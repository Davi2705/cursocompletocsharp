namespace ExercicioCalculadora
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Programa calculadora 

            // Variáveis 
            double operacao;

            // Entrada de numeros
            Console.WriteLine("Digite dois numeros que dejas caucular");
            Console.WriteLine();

            Console.Write("Primeiro numero: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.Write("Segundo numero: ");
            double num2 = double.Parse(Console.ReadLine());

            // Entrada de sinal de operação 

            Console.Write("Informe o sinal da operação que deseja realizar: ");
            string sinal = Console.ReadLine();
            if (sinal == "+")
            {
                operacao = num1 + num2;
            } else if(sinal == "-")
            {
                operacao = num1 - num2;
            } else if (sinal == "/")
            {
                operacao = num1 / num2;
            } else
            {
                operacao = num1 * num2;
            }

            Console.WriteLine("\nO resultado é: " + operacao);
        }
    }
}
