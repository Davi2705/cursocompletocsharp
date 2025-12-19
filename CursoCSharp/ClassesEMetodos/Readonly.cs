using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{

    public class Cliente
    {
        public string Nome;
        readonly DateTime Nascimento; // Gera um atributo imutável, não pode ser alterado
        // const int x = 100; é uma contante que deve ser informado seu valor direto na atribuição 

        public Cliente(string nome, DateTime nascimento)
        {
            Nome = nome;
            Nascimento = nascimento;

            //Nascimento = new DateTime(2020, 10, 10);
        }

        public string GetDataNascimento()
        {
            return String.Format("{0}/{1}/{2}", Nascimento.Day, 
                Nascimento.Month, Nascimento.Year);
        }
    }

    internal class Readonly
    {
        public static void Executar()
        {
            var novoCliente = new Cliente("Ana Silva", new DateTime(1987, 5, 22));
            Console.WriteLine(novoCliente.Nome);
            Console.WriteLine(novoCliente.GetDataNascimento());

            // novoCliente.GetDataNascimento = new DateTime(2020, 10, 10);
        }
    }
}
