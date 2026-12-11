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
        int cislo = 42;
        object obal = cislo;        // boxing, vznikne nový objekt na haldě
        int zpet = (int)obal;       // unboxing

        cislo = 100;
        Console.WriteLine(obal);    // 42, obal je nezávislá kopie
        // long chyba = (long)obal; // InvalidCastException, unboxing vyžaduje původní typ
    }
}
