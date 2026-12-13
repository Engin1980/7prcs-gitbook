// Ukázka z kapitoly „Práce se soubory“, oddíl „Třídy Stream a FileStream“
// Zdroj: datove-typy/prace-se-soubory/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad08;

public static class Priklad
{
    public const string Popis = "Třídy Stream a FileStream (README.md)";

    public static async Task Spustit()
    {
        using var stream = new FileStream("data.bin", FileMode.Create, FileAccess.Write);
        byte[] data = { 72, 101, 106 };
        stream.Write(data, 0, data.Length);
    }
}
