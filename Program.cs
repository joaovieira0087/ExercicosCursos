    using System;
    using System.Drawing;
    using System.Globalization;
    using System.Net.NetworkInformation;
    using System.Reflection.Emit;

    namespace ExerciciosPropostos
    {
        class Program
        {
            static void Main(string[] args)
            {
                double idade = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                string maior =(idade >= 18) ? "maior" : "menor";
                 
                Console.WriteLine(maior);

            }
        }
    }