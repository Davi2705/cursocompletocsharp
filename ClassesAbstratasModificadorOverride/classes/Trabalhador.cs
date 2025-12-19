using System;
using System.Collections.Generic;


namespace ClassesAbstratasModificadorOverride.classes
{
    public class Trabalhador
    {
        public  string name { get; set; }
        protected decimal baseSalary;

        public Trabalhador(string name, decimal baseSalary)
        {
            this.name = name;
            this.baseSalary = baseSalary;
        }

        public virtual decimal CalcularPagamento()
        {
            return baseSalary;
        }

    }
}
