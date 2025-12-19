using System;

namespace Heranca
{
    /* Herança herda os atributos da classe principal
     * Segue explo de como trabalhar com herança em C#
     */

    // Classe mãe
    public class Alessandra
    {
        public int valor = 10;
    }

    // Classe que vai herdar (filha)
    public class Joao : Alessandra
    {
        // Metodo dentro da classe
        public int PegarValor()
        {
            return this.valor;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Instanciando a classe filha para obter os atributos da classe mãe 
            var joao = new Joao();

            // Imprimir valores 
            Console.WriteLine(joao.PegarValor());

        }
    }
}
