namespace Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            string[] nomes;

            nomes = new string[5];

            nomes[0] = "Joana";
            nomes[1] = "Roberto";
            nomes[2] = "João";
            nomes[3] = "Natália";
            nomes[4] = "Ana";

            Console.WriteLine(nomes[4]);

            foreach(string nome in nomes)
            {
                Console.WriteLine(nome);
            }

            */

            // 10 números inteiros > 0
            // Vetor que armazena números pares 
            // Vetor que armazena números ímpares 
            // Exibir TODOS os vetores em ordem crescente 

            int[] numeros = new int[10];
            int[] pares = new int[10];
            int[] impares = new int[10];

            for (int p = 0; p < numeros.Length; p++)
            {
                Console.WriteLine("Digite um numero maior do que zero");
                numeros[p] = int.Parse(Console.ReadLine());
            }

            for (int p = 0; p < numeros.Length; p++)
            {
                if (numeros[p] % 2 == 0)
                {
                    pares[p] = numeros[p];
                }
                else
                {
                    impares[p] = numeros[p];
                }
            }

            // Ordenar vetores
            Array.Sort(numeros);
            Array.Sort(pares);
            Array.Sort(impares);

            Console.WriteLine("Estes são os números que você digitou:");
            foreach (int numero in numeros)
            {
                Console.WriteLine(numero);
            }

            Console.WriteLine("\n\nEstes são os numeros pares:");
            foreach (int numero in pares)
            {
                if (numero !=0) Console.WriteLine(numero);
            }

            Console.WriteLine("\n\nEstes são os numeros ímpares:");
            foreach (int numero in impares)
            {
                if (numero != 0) Console.WriteLine(numero);
            }
        }
    }
}
