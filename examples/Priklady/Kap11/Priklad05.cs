// Ukázka z kapitoly „Rozhraní“, oddíl „Polymorfní využití rozhraní“
// Zdroj: rozhrani.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Kap11.Priklad02;   // Student z dřívější ukázky
using Kap11.Priklad01;   // IPojmenovany z dřívější ukázky

namespace Kap11.Priklad05;

public static class Priklad
{
    public const string Popis = "Polymorfní využití rozhraní (rozhrani.md)";

    public static async Task Spustit()
    {
        var people = new List<INamed>
        {
            new Student("Eva"),
            new Teacher("Jan"),
            new Student("Petr")
        };

        foreach (INamed human in people)
        {
            Console.WriteLine(human.Introduce());
        }
    }
}
