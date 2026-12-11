// Ukázka z kapitoly „Práce se soubory“, oddíl „Kopírování a přesouvání souborů“
// Zdroj: datove-typy/prace-se-soubory/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap19.Priklad07;

public static class Priklad
{
    public const string Popis = "Kopírování a přesouvání souborů (README.md)";

    public static async Task Spustit()
    {
        File.Copy("pozdrav.txt", "zaloha.txt", overwrite: true);
        File.Move("zaloha.txt", Path.Combine("data", "zaloha.txt"));
    }
}
