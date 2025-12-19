using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    internal class Props
    {

        public class CarroOpcional
        {
            double desconto = 0.1;

            string nome;
            public string Nome
            {
                get
                {
                    return "Opcional: " + nome;
                }
                set
                {
                    nome = value;
                }
            }

            // Proprieidade autoimplementada 
            public  double Preco { get; set; }

            // Somente leitura 
            public double PrecoComDesconto
            {
                get => Preco - (desconto * Preco); // Lambda
                //get {
                //     return Preco - (desconto * Preco);
                //}
            }

            public CarroOpcional()
            {

            }

            public CarroOpcional(string nome, double preco)
            {
                this.nome = nome;
                Preco = preco;
            }
        }

        public static void Executar()
        {
            var op1 = new CarroOpcional("Ar Condicionado", 3499.9);
            Console.WriteLine("Opcional 1 com desconto: {0}", op1.PrecoComDesconto);

            // op1.PrecoComDesconto = 3000;

            var op2 = new CarroOpcional();
            op2.Nome = "Direção Elétrica";
            op2.Preco = 2349.9;

            Console.WriteLine(op1.Nome);
            Console.WriteLine("Preço opcional 1: {0}", op1.Preco);

            Console.WriteLine(op2.Nome);
            Console.WriteLine("Preço opcional 2: {0}", op2.Preco);
            Console.WriteLine("Opcional 2 com desconto: {0}", op2.PrecoComDesconto);
        }
    }
}
