// Ukázka z kapitoly „Datové typy v C#“, oddíl „Checked a unchecked konverze (checked, unchecked)“
// Zdroj: datove-typy/datove-typy-v-c/datove-typy-v-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad16;

public static class Priklad
{
    public const string Popis = "Checked a unchecked konverze (checked, unchecked) (datove-typy-v-c-rozsireni.md)";

    public static async Task Spustit()
    {
        int velke = int.MaxValue;

        try
        {
            int vysledek = checked(velke + 1);
        }
        catch (OverflowException)
        {
            Console.WriteLine("Došlo k přetečení.");
        }
    }
}
