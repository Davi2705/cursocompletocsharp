using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Colecoes
{
    internal class Array
    {
        public static void Executar()
        {
            string[] alunos = new string[5];
            alunos[0] = "Anderson";
            alunos[1] = "Bia";
            alunos[2] = "Carlos";
            alunos[3] = "Daniela";
            alunos[4] = "Emanuel";

            foreach (var aluno in alunos)
            {
                Console.WriteLine(aluno);
            }

            Console.WriteLine();

            double somatorio = 0;
            double[] notas = { 9.7, 4.8, 8.4, 8.2, 6.8 };

            foreach (var nota in notas)
            {
                somatorio += nota;
                Console.WriteLine(somatorio);
            }

            Console.WriteLine();

            // 2º Opção de leitura do Array acima
            //for(int i = 0; i < alunos.Length; i++)
            //{
            //    somatorio += notas[i];
            //    Console.WriteLine("Somatorio usando for: {
            //    0}",somatorio);
            //}

            //Console.WriteLine();

            double media = somatorio / notas.Length;
            Console.WriteLine("Média = {0}", media);

            Console.WriteLine();

            char[] letras = { 'A', 'r', 'r', 'a', 'y' };
            string palavra = new string(letras);
            Console.WriteLine(palavra);
        }
    }
}
