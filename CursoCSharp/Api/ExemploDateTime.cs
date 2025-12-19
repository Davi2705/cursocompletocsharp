using System;


namespace CursoCSharp.Api
{
    class ExemploDateTime
    {
        public static void Executar()
        {
            var dateTime = new DateTime(year: 2030, month: 2, day: 6);

            Console.WriteLine($"Dia { dateTime.Day}");
            Console.WriteLine($"Mês {dateTime.Month}");
            Console.WriteLine($"Ano { dateTime.Year}");

            Console.WriteLine();

            // dia atual sem horas 
            var hoje = DateTime.Today;
            Console.WriteLine($"hoje é {hoje}");

            Console.WriteLine();

            // dia atual com horas 
            var diaAtual = DateTime.Now;
            Console.WriteLine($"Dia atual {diaAtual}");
            Console.WriteLine($"hora {diaAtual.Hour}");
            Console.WriteLine($"minutos {diaAtual.Minute}");

            Console.WriteLine();

            // Acionar dia de amanhã 
            var amanha = diaAtual.AddDays(1);
            Console.WriteLine($"amanhã nesse horário é {amanha}");

            Console.WriteLine();

            // Acionar dia de ontem 
            var ontem = diaAtual.AddDays(-1);
            Console.WriteLine($"ontem nesse horário era {ontem}");
            Console.WriteLine();

            Console.WriteLine(diaAtual.ToString("dd"));
            Console.WriteLine(diaAtual.ToString("d"));
            Console.WriteLine(diaAtual.ToString("D")); // Padrão para qual o sis. esta configurado, no caso Brasil
            Console.WriteLine(diaAtual.ToString("g"));
            Console.WriteLine(diaAtual.ToString("G"));
            Console.WriteLine(diaAtual.ToString("dd-MM-yyyy HH:mm"));
        }
    }
}
