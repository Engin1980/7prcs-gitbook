// Ukázka z kapitoly „Asynchronní programování“, oddíl „Návratové typy Task a Task\<T\>“
// Zdroj: techniky/asynchronni-programovani/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad03;

public static class Priklad
{
    public const string Popis = "Návratové typy Task a Task<T> (README.md)";

    public static async Task Spustit()
    {
        static async Task PrintAsync()                  // bez hodnoty
        {
            await Task.Delay(500);
            Console.WriteLine("Hotovo");
        }

        static async Task<int> AddUpAsync(int a, int b) // s hodnotou
        {
            await Task.Delay(500);
            return a + b;                               // zabalí se do Task<int>
        }
    }
}
