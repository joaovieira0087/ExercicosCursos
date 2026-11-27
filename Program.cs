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
                DateTime LancamentoBoleto = DateTime.Now;

                DateTime VencimentoBoleto = LancamentoBoleto.AddDays(7);

                if(LancamentoBoleto <= VencimentoBoleto) {
                   Console.WriteLine("Boleto Valido"); 
                } else {
                    Console.WriteLine("Vencido");
                }
                
            }
        }
    }