// Ukázka z kapitoly „Datový typ String“, oddíl „Interpolace, raw a verbatim řetězce“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad11;

public static class Priklad
{
    public const string Popis = "Interpolace, raw a verbatim řetězce";

    public static async Task Spustit()
    {
        string json = """
            {
                "jmeno": "Eva",
                "vek": 30
            }
            """;
        Console.WriteLine(json);
    }
}
