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
        var queue = new Queue<string>();
        queue.Enqueue("první");
        queue.Enqueue("druhý");
        Console.WriteLine(queue.Dequeue());   // první
        Console.WriteLine(queue.Peek());      // druhý, jen nahlédnutí

        var stack = new Stack<string>();
        stack.Push("a");
        stack.Push("b");
        Console.WriteLine(stack.Pop());     // b
        Console.WriteLine(stack.Peek());    // a
    }
}
