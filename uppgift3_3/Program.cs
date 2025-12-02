using System;
namespace Uppgift3_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur många timmar ska du hyra bilen");
            int timmar = int.Parse(Console.ReadLine());
            if (timmar <= 11)
            {
                int kostnad = timmar * 80;
                Console.WriteLine("Kostnaden för att hyra bilen är " + kostnad + " kr");
            }
            else
            {
                int kostnad = 950;
                Console.WriteLine("Kostnaden för att hyra bilen är " + kostnad + " kr");
            }
        }

    }
}
