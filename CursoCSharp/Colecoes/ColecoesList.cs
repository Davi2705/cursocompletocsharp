using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Colecoes
{

    public class Produto
    {
        public string Nome;
        public double Preco;

        public Produto(string nome, double preco)
        {
            Nome = nome;
            Preco = preco;
        }

        //public override bool Equals(object? obj)
        //{
        //    Produto outroProduto = (Produto)obj;
        //    bool mesmoNome = Nome == outroProduto.Nome;
        //    bool mesmoPreco = Preco == outroProduto.Preco;
        //    return mesmoNome && mesmoPreco; ;
        //}

        public override int GetHashCode()
        {
            return Nome.Length;
        }
    }

    class ColecoesList
    {
        public static void Executar()
        {
            var livro = new Produto("Game of thrones", 49.9);

            var carrinho = new List<Produto>();
            carrinho.Add(livro); // ADD adiciona somente o produto instaciado desejado

            var combo = new List<Produto>
            {
                new Produto("Camisa", 29.9),
                new Produto("8ª Temporada Game of Thrones", 99.9),
                new Produto("Poster", 10)
            };

            carrinho.AddRange(combo); // ADDRANGE adiciona todos os produtos da lista
            Console.WriteLine("itens da lista: " + carrinho.Count);

            carrinho.RemoveAt(3); // REMOVEAT Remove um produto da posição

            foreach(var item in carrinho)
            {
                Console.Write(carrinho.IndexOf(item)); // INDEXOF pega o indice 
                Console.WriteLine($" {item.Nome} {item.Preco}");
            }

            Console.WriteLine();

            Console.WriteLine(carrinho.Count);
            carrinho.Add(livro);
            Console.WriteLine(carrinho.Count);
            Console.WriteLine(carrinho.LastIndexOf(livro));

        }
    }
}
