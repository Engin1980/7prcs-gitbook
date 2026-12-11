// Ukázka z kapitoly „Kolekce a LINQ“, oddíl „Kolekce Queue\<T\> a Stack\<T\>“
// Zdroj: datove-typy/kolekce/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap15.Priklad05;

public static class Priklad
{
    public const string Popis = "Kolekce Queue<T> a Stack<T> (README.md)";

    public static async Task Spustit()
    {
        var fronta = new Queue<string>();
        fronta.Enqueue("první");
        fronta.Enqueue("druhý");
        Console.WriteLine(fronta.Dequeue());   // první
        Console.WriteLine(fronta.Peek());      // druhý, jen nahlédnutí

        var zasobnik = new Stack<string>();
        zasobnik.Push("a");
        zasobnik.Push("b");
        Console.WriteLine(zasobnik.Pop());     // b
        Console.WriteLine(zasobnik.Peek());    // a
    }
}
