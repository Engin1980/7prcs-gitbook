// Ukázka z kapitoly „Práce se soubory“, oddíl „Čtení a zápis binárních dat“
// Zdroj: datove-typy/prace-se-soubory/prace-se-soubory-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad14;

public static class Priklad
{
    public const string Popis = "Čtení a zápis binárních dat (prace-se-soubory-rozsireni.md)";

    public static async Task Spustit()
    {
        using (var w = new BinaryWriter(File.Create("cisla.bin")))
        {
            w.Write(42);
            w.Write(3.14);
            w.Write("Eva");
        }

        using (var r = new BinaryReader(File.OpenRead("cisla.bin")))
        {
            int a = r.ReadInt32();         // musí se číst ve stejném pořadí a typech
            double b = r.ReadDouble();
            string c = r.ReadString();
            Console.WriteLine($"{a}, {b}, {c}");   // 42, 3,14, Eva
        }
    }
}
