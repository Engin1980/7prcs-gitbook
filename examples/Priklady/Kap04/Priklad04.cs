// Ukázka z kapitoly „Datové typy v C#“, oddíl „Datový typ enum“
// Zdroj: datove-typy/datove-typy-v-c/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad04;

enum Den { Pondeli, Utery, Streda, Ctvrtek, Patek, Sobota, Nedele }

public static class Priklad
{
    public const string Popis = "Datový typ enum (README.md)";

    public static async Task Spustit()
    {
        Den dnes = Den.Streda;
        Console.WriteLine(dnes);          // Streda
        Console.WriteLine((int)dnes);     // 2

        if (dnes == Den.Sobota || dnes == Den.Nedele)
        {
            Console.WriteLine("Víkend");
        }
    }
}
