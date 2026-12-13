// Ukázka z kapitoly „Rozhraní“, oddíl „Další možnosti“
// Zdroj: rozhrani.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap11.Priklad06;

interface IA { void Print(); }

interface IB { void Print(); }

class C : IA, IB
{
    void IA.Print() => Console.WriteLine("Z rozhraní A");
    void IB.Print() => Console.WriteLine("Z rozhraní B");
}

public static class Priklad
{
    public const string Popis = "Další možnosti (rozhrani.md)";

    public static async Task Spustit()
    {
        IA a = new C();
        a.Print();   // Z rozhraní A
    }
}
