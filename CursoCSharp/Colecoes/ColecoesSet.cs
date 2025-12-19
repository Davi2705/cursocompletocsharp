using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Colecoes
{
    class ColecoesSet
    {
        public static void Executar()
        {
            var livro = new Produto("Game of thrones", 49.9);

            var carrinho = new HashSet<Produto>();
            carrinho.Add(livro); // ADD adiciona somente o produto instaciado desejado

            var combo = new HashSet<Produto>
            {
                new Produto("Camisa", 29.9),
                new Produto("8ª Temporada Game of Thrones", 99.9),
                new Produto("Poster", 10),
                new Produto("Poster", 10) // GetHashCode dentro de ColecoesList
            };
            //HasSet não funciona mais INCICE
            carrinho.UnionWith(combo); // UNIONWITH adiciona todos os produtos da lista que não se repete
            Console.WriteLine("itens da lista: " + carrinho.Count);

            //carrinho.RemoveAt(3); // REMOVEAT Remove um produto da posição

            foreach (var item in carrinho)
            {
                //Console.Write(carrinho.IndexOf(item)); // INDEXOF pega o indice 
                Console.WriteLine($" {item.Nome} {item.Preco}");
            }

            Console.WriteLine();

            Console.WriteLine(carrinho.Count);
            carrinho.Add(livro);
            Console.WriteLine(carrinho.Count);
            //Console.WriteLine(carrinho.LastIndexOf(livro));

            // SET NÃO ACEITA REPETIÇÃO DE INDICE 

        }
    }
}
