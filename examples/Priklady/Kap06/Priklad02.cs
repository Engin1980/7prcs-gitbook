// Ukázka z kapitoly „Referenční datové typy“, oddíl „Vytvoření instance pomocí operátoru new“
// Zdroj: datove-typy/referencni-datove-typy/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap06.Priklad01;   // Person z dřívější ukázky

namespace Kap06.Priklad02;

public static class Priklad
{
    public const string Popis = "Vytvoření instance pomocí operátoru new (README.md)";

    public static async Task Spustit()
    {
        Person eva = new Person();
        eva.Name = "Eva";
        eva.Age = 30;
        eva.Introduce();      // Jmenuji se Eva a je mi 30 let.

        var jan = new Person { Name = "Jan", Age = 25 };   // inicializátor objektu
        jan.Introduce();
    }
}
