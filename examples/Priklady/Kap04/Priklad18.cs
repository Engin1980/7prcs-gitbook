// Ukázka z kapitoly „Datové typy v C#“, oddíl „Statické a instanční členy“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad18;

class Student
{
    public string Name = "";        // instanční člen: každý student má své jméno
    public static int Count;         // statický člen: jediný pro celý program
}

public static class Priklad
{
    public const string Popis = "Statické a instanční členy";

    public static async Task Spustit()
    {
        var a = new Student { Name = "Eva" };
        var b = new Student { Name = "Petr" };
        Student.Count = 2;                   // přístup přes název typu

        Console.WriteLine(a.Name);          // Eva
        Console.WriteLine(b.Name);          // Petr
        Console.WriteLine(Student.Count);    // 2
    }
}
