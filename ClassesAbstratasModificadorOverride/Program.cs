using System.Threading.Channels;
using ClassesAbstratasModificadorOverride.classes;

namespace ClassesAbstratasModificadorOverride
{
    /*
    // Classe (forma) abstrata, não muda valores
    abstract class Forma
    {
        public abstract int CalcularArea();
    }

    // Classe específica da forma, herdando parametros da classe principal
    class Quadrado : Forma
    {
        int lado;
        public Quadrado(int n) => lado = n;

        /*O override em C# é utilizado para substituir (ou sobrescrever) um método de uma classe base em
         * uma classe derivada. Quando você usa o override, você está redefinindo o comportamento de um
         * método herdado, fornecendo uma implementação personalizada para a classe derivada.
         
        public override int CalcularArea() => lado* lado;
    */

}

internal class Program
    {
        static void Main(string[] args)
        {
        /*
            var qd = new Quadrado(12);
            Console.WriteLine($"Área do quadrado = {qd.CalcularArea()}");
        */

        var trabalhador1 = new vendasTrabalhador("Ana", 1000, 500);
        var trabalhador2 = new Trabalhador("Robson", 1200);

        Console.WriteLine($"Trabalhador1: {trabalhador1.name} ganhou: {trabalhador1.CalcularPagamento()}");
        Console.WriteLine($"Trabalhador2: {trabalhador2.name} ganhou: {trabalhador2.CalcularPagamento()}");

        }

    }

