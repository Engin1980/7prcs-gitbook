// Ukázka z kapitoly „Datový typ String“, oddíl „Spojování řetězců“
// Zdroj: datove-typy/string/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad03;

public static class Priklad
{
    public const string Popis = "Spojování řetězců (README.md)";

    public static async Task Spustit()
    {
        string jmeno = "Eva";
        string prijmeni = "Nováková";
        string cele = jmeno + " " + prijmeni;
        Console.WriteLine(cele);   // Eva Nováková
    }
}
