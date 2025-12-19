using System;
using System.Collections.Generic;
using ClassesAbstratasModificadorOverride.classes;

namespace ClassesAbstratasModificadorOverride.classes
{
    public class vendasTrabalhador : Trabalhador
    {
        private decimal salesBonus;

        public vendasTrabalhador(string name, decimal baseSalary,
            decimal salesBonus) : base(name, baseSalary)
        {
            this.salesBonus = salesBonus;
        }

        public override decimal CalcularPagamento()
        {
            return baseSalary + salesBonus;

        }
    }
}

