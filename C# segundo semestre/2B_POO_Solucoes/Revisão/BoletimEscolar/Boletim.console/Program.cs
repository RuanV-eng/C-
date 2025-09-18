using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boletim.console
{
    internal class Program
    {
        static void Main(string[] args)
        {


            int QtD = 5;

            string[] nomes = new string[QtD];
            int[] idades = new int[QtD];

            for(int i = 0; i < QtD; i++)
            {
                Console.Clear();
                Console.WriteLine($"Cadastrando Registro {i}");
                Console.Write("nome:");
                nomes [i] = Console.ReadLine();

                Console.Write("idade:");
                idades[i] = int.Parse(Console.ReadLine());



            }


        }
    }
}
           


           