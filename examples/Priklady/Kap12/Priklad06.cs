// Ukázka z kapitoly „Polymorfismus“, oddíl „Přetypování pomocí as a explicitní konverze“
// Zdroj: polymorfismus.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap12.Priklad04;   // Dog z dřívější ukázky

namespace Kap12.Priklad06;

class Cat : Animal
{
    public override string Sound() => "Mňau";
}

public static class Priklad
{
    public const string Popis = "Přetypování pomocí as a explicitní konverze (polymorfismus.md)";

    public static async Task Spustit()
    {
        Animal z = new Cat();

        Dog? a = z as Dog;          // null, objekt není pes
        Console.WriteLine(a == null);   // True

        // Dog b = (Dog)z;          // InvalidCastException za běhu

        Animal other = new Dog();
        Dog c = (Dog)other;          // v pořádku, objekt skutečně je pes
    }
}
