using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace operatos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 10, b = 20, result;
            result = a + b;
            bool conditions;
            Console.WriteLine("+ "+result);
            result = a - b;
            Console.WriteLine("- "+result);
            result = a * b;
            Console.WriteLine("* "+result);
            result = a / b;
            Console.WriteLine("/ "+result);
            result = a % b;
            Console.WriteLine("% "+result);
            conditions = a > b;
            Console.WriteLine("> "+conditions);
            conditions = a < b;
            Console.WriteLine("< "+conditions);
            conditions = a != b;
            Console.WriteLine("!= "+conditions);
            conditions = a == b;
            Console.WriteLine("== "+conditions);
            conditions = a <= b;
            Console.WriteLine("<= "+conditions);
            conditions = a >= b;
            Console.WriteLine(">= "+conditions);
            result = a | b;
            Console.WriteLine("bitwise OR "+result);
            result = a ^ b;
            Console.WriteLine("bitwise XOR "+result);
            result = a & b;
            Console.WriteLine("bitwise AND "+result);
            result = a++ * --b;
            Console.WriteLine("logical functions "+result);
            result = (a < b) ? a : b;
            Console.WriteLine("ternary operator "+result);
            Console.ReadKey();

        }
    }
}
