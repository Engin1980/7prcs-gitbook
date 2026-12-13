// Ukázka z kapitoly „Datové typy v C#“, oddíl „Konverze pomocí Convert a Parse (Convert, Parse)“
// Zdroj: datove-typy/datove-typy-v-c/datove-typy-v-c-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad21;

public static class Priklad
{
    public const string Popis = "Konverze pomocí Convert a Parse (Convert, Parse) (datove-typy-v-c-rozsireni.md)";

    public static async Task Spustit()
    {
        int a = int.Parse("42");
        double b = Convert.ToDouble("2,5");     // závisí na kultuře, viz kapitolu o String
        int c = Convert.ToInt32(3.7);           // 4, Convert zaokrouhluje
        int d = (int)3.7;                       // 3, přetypování odřezává
    }
}
