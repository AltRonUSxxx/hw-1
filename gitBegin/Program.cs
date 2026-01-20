using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gitBegin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"{DateTime.Now:D}");
            Console.Write("Say ur name: ");
            string name = Console.ReadLine();
            Console.WriteLine($"Okey, {name}, how old are you?");
            string age = "";
            foreach (char k in Console.ReadLine())
            {
                if(Char.IsDigit(k))
                {
                    age += k;
                }
            }
            Console.WriteLine($"{age}!?, wow");
            Console.WriteLine($"That's means that u were born in {Convert.ToInt32(DateTime.Now.Year)-Convert.ToInt32(age)}");
        }
    }
}
