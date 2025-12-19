namespace Delegates
{
    internal class Program
    {
        delegate void Operacao(int num1, int num2);
        static void Main(string[] args)
        {
            Matematica m = new Matematica();

            Operacao conta = null;

            conta += m.Multiplicar;

            conta(10, 2);

            Console.ReadKey();
        }
    }
}
