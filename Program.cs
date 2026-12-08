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
                Order order = new Order
                {
                    Id = 1800,
                    MomentoPedido = DateTime.Now,
                    Status = OrderStatus.Enviado
                };

                Console.WriteLine(order);

                string txt = OrderStatus.Enviado.ToString();
                Console.WriteLine(txt);
            }
        }
    }