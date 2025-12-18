using System;
namespace Inlamningsuppgift4._5niv2;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Skriv in ett heltal:");
        string heltal = Console.ReadLine();

        string nyttTal = ""; 

        for (int i = 0; i < heltal.Length; i++)
        {
            string tecken = heltal[i].ToString();
            int siffra = int.Parse(tecken);
            siffra = (siffra + 1) % 10;
            nyttTal += siffra.ToString();
        }

        Console.WriteLine("Det nya talet blir: " + nyttTal);
    }
}
