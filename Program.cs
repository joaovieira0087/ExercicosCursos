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
                string original = "    ";

                string s1 = original.ToUpper(); // deixa tudo maiúsculo
                string s2 = original.ToLower(); // deixa minúsculo
                string s3 = original.Trim(); // tira espaços no começo e no final
                int n1 = original.IndexOf("abc"); // pesquisa dentro da string
                int n2 = original.LastIndexOf("G"); // pesquisa o ultimo termo correspondente
                string s4 = original.Substring(3); // pega a partir desse trecho
                string s5 = original.Substring(3, 5); // pega somenete esse trecho
                string s6 = original.Replace('a', 'z'); // troca um caractere pelo outro
                string s7 = original.Replace("abc", "joao"); // troca um trecho pelo outro
                bool b1 = String.IsNullOrEmpty(original); // verifica se e null ou vazia
                bool b2 = String.IsNullOrWhiteSpace(original); // null ou espaço em branco

                Console.WriteLine("-" + original + "-");
                Console.WriteLine(s1); 
                Console.WriteLine(s2);
                Console.WriteLine("-" + s3 + "-");
                Console.WriteLine(n1);
                Console.WriteLine(n2);
                Console.WriteLine(s4);
                Console.WriteLine(s5);
                Console.WriteLine(s6);
                Console.WriteLine(s7);
                Console.WriteLine(b1);
                Console.WriteLine(b2);
  
            }
        }
    }