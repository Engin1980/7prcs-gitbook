// Ukázka z kapitoly „Referenční datové typy“, oddíl „Vytvoření instance pomocí operátoru new“
// Zdroj: datove-typy/referencni-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap06.Priklad01;   // Osoba z dřívější ukázky

namespace Kap06.Priklad02;

public static class Priklad
{
    public const string Popis = "Vytvoření instance pomocí operátoru new (README.md)";

    public static async Task Spustit()
    {
        Osoba eva = new Osoba();
        eva.Jmeno = "Eva";
        eva.Vek = 30;
        eva.Predstav();      // Jmenuji se Eva a je mi 30 let.

        var jan = new Osoba { Jmeno = "Jan", Vek = 25 };   // inicializátor objektu
        jan.Predstav();
    }
}
