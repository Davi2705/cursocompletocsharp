using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    public class Moto
    {
        private string Marca;
        private string Modelo;
        private uint Cilindrada;
        //private int Cilindrada;
        
        public Moto(string marca, string modelo, uint cilindrada)
        {
            Marca = marca;
            Modelo = modelo;
            Cilindrada = cilindrada;
        }

        public Moto()
        {

        }

        public string GetMarca()
        {
            return Marca;
        }

        public string SetMarca(string marca)
        {
            return Marca = marca;
        }

        public string GetModelo()
        {
            return Modelo;
        }

        public string SetModelo(string modelo)
        {
            return Modelo = modelo;
        }

        public uint GetCilindrada()
        {
            return Cilindrada;
        }

        public void SetCilindrada(uint cilindrada) 
        {
            // 1º Opção
            //if(cilindrada > 0)
            //{
            //    Cilindrada = cilindrada;
            //}
            // 2º Opção
            //Cilindrada = Math.Abs(cilindrada); // Abs pega o valor negativo e joga para positivo
            Cilindrada = Cilindrada; // 3º Opção mudar o parametro da variável para uint que não aceita valor negativo
        }
    }

    class GetSet
    {
        public static void Executar()
        {
            var moto1 = new Moto("Kawasaki", "Ninja ZR-6R", 635);

            Console.WriteLine(moto1.GetMarca());
            Console.WriteLine(moto1.GetModelo());
            Console.WriteLine(moto1.GetCilindrada());

            Console.WriteLine();

            var moto2 = new Moto();
            moto2.SetMarca("Honda");
            moto2.SetModelo("CG TiTan");
            moto2.SetCilindrada(150);
            Console.WriteLine(moto2.GetMarca() + " " + moto2.GetModelo()
                + " " + moto2.GetCilindrada());
        }
    }
}


