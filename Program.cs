using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zahlen_sortieren_manuell
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int zahl1 = ReadInt("Geben Sie bitte die erste Zahl ein: ");
            int zahl2 = ReadInt("Geben Sie bitte die zweite Zahl ein: ");
            int zahl3 = ReadInt("Geben Sie bitte die dritte Zahl ein: ");

            SortThreeNumbers(ref zahl1, ref zahl2, ref zahl3);

            Console.WriteLine($"Sortierte Zahlen: {zahl1}, {zahl2}, {zahl3}");
        }

        static int ReadInt(string text)
        {
            Console.WriteLine(text);
            int value;
            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.WriteLine("Geben Sie bitte eine gültige Zahl ein!");
            }
            return value;
        }

        static void SortThreeNumbers(ref int zahl1, ref int zahl2, ref int zahl3)
        {
            int temp;

            if (zahl1 > zahl2)
            {
                temp = zahl1;
                zahl1 = zahl2;
                zahl2 = temp;
            }

            if (zahl1 > zahl3)
            {
                temp = zahl1;
                zahl1 = zahl3;
                zahl3 = temp;
            }

            if (zahl2 > zahl3)
            {
                temp = zahl2;
                zahl2 = zahl3;
                zahl3 = temp;
            }
        }
    }
}
