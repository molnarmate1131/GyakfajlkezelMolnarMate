using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Gyakfajlkezel_MolnarMate1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //using StreamReader = new StreamReader("doga.txt");
            string writetext = "Nagyon szeretem a gyakorlati munkákat";
            File.WriteAllText("doga.txt", writetext);
        }
    }
}
