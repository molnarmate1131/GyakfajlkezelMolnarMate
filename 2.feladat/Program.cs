using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _2.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] sorok = File.ReadAllLines("gyumolcs.txt");
            int szamlalo = sorok.Length;
            Console.WriteLine($"A sorok száma {szamlalo}");

            Console.ReadKey();
        }
    }
}
