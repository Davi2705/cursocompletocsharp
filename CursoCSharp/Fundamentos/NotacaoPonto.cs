using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos
{
    // A importancia de usar pontos para fazer chamadas diferentes
    internal class NotacaoPonto
    {
        public static void Executar() 
        {
            var saudacao = "Olá".ToUpper().Insert(3, " Word")
                .Replace("Word", "Mundo");
            Console.WriteLine(saudacao);

            Console.WriteLine("Teste".Length);

            Console.WriteLine( );

            string valorImportante = null;
            Console.WriteLine(valorImportante?.Length);

        }
    }
}
