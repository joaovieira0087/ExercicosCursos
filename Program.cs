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
                string[] posi = Console.ReadLine().Split(' ');
                int m = int.Parse(posi[0]);
                int n = int.Parse(posi[1]);

                int[,] mat = new int[m,n];

                for(int i = 0; i < m; i++)
                {
                    string[] vet = Console.ReadLine().Split(' ');
                    for(int j = 0; j < n; j++)
                    {
                        mat[i,j] = int.Parse(vet[j]);
                    }
                }

                int numero = int.Parse(Console.ReadLine());

                for(int i = 0; i < m; i++)
                {
                    for(int j = 0; j < n; j++)
                    {
                        if(mat[i,j] == numero)
                        {
                            Console.WriteLine("posição " + i+","+j);

                            if(j - 1 >= 0)
                            {
                                Console.WriteLine("left: "+ mat[i,j - 1]);
                            }
                            if(j + 1 < n)
                            {
                                Console.WriteLine("right: "+ mat[i,j + 1]);
                            }
                            
                            if(i - 1 >= 0)
                            {
                                Console.WriteLine("top: " + mat[i - 1, j]);
                            }
                            
                            if(i + 1 >= m)
                            {
                                Console.WriteLine("down: " + mat[i + 1, j]);
                            }
                            
                        }
                    }
                }
            }
        }
    }