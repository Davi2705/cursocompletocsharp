using System;

namespace Interfaces
{
    /*Em C#, uma interface define um contrato que as classes podem implementar. Ou seja, uma interface
     * estabelece um conjunto de métodos e propriedades que as classes que implementarem essa interface
     * devem fornecer. Porém, uma interface não contém implementação de métodos, apenas suas
     * assinaturas. A ideia por trás das interfaces é garantir que as classes que as implementam sigam uma
     * estrutura ou comportamento padrão, sem definir como os métodos devem ser executados.
     */

    interface Icontrole
    {
        void ApertarBotao();
    }

    interface Itela
    {
        void Pintar();
    }

    // Classe base herdando as duas interfaces
    // A interface serve como assinatura e não implementa metodos, somente obriga a classe que vai herdar a seguir com os mesmos padrãos do metodo
    class ClasseBase : Icontrole, Itela
    {
        public void ApertarBotao()
        {

        }

        public void Pintar()
        {

        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
