// Ukázka z kapitoly „Polymorfismus“, oddíl „Typová kontrola pomocí is“
// Zdroj: polymorfismus.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap12.Priklad04;   // Dog z dřívější ukázky

namespace Kap12.Priklad05;

public static class Priklad
{
    public const string Popis = "Typová kontrola pomocí is (polymorfismus.md)";

    public static async Task Spustit()
    {
        Animal z = new Dog();

        if (z is Dog dog)
        {
            Console.WriteLine("Je to pes: " + dog.Sound());   // proměnná pes je typu Dog
        }

        Console.WriteLine(z is Animal);   // True, pes je také zvíře
        Console.WriteLine(z is not null); // True
    }
}
