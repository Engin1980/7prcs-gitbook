// Ukázka z kapitoly „Hodnotové datové typy, struct“, oddíl „Boxing hodnotových typů“
// Zdroj: datove-typy/hodnotove-datove-typy/hodnotove-datove-typy-rozsireni.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap05.Priklad10;

public static class Priklad
{
    public const string Popis = "Boxing hodnotových typů (hodnotove-datove-typy-rozsireni.md)";

    public static async Task Spustit()
    {
        int number = 42;
        object boxed = number;        // boxing, vznikne nový objekt na haldě
        int back = (int)boxed;       // unboxing

        number = 100;
        Console.WriteLine(boxed);    // 42, obal je nezávislá kopie
        // long chyba = (long)boxed; // InvalidCastException, unboxing vyžaduje původní typ
    }
}
