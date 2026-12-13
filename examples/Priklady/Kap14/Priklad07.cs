// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Operátor null-coalescing assignment (??=)“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad07;

public static class Priklad
{
    public const string Popis = "Operátor null-coalescing assignment (??=)";

    public static async Task Spustit()
    {
        string? text = null;
        // bez operátoru
        if (text == null)
        {
            text = "výchozí";
        }

        // s operátorem ??=
        text ??= "výchozí";

        // líná inicializace seznamu
        List<string>? items = null;
        items ??= new List<string>();    // vytvoří se jen jednou, při prvním použití
        items.Add("první");
    }
}
