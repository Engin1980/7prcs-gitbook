// Ukázka z kapitoly „Dědičnost“, oddíl „Další možnosti“
// Zdroj: dedicnost-1.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap10.Priklad07;

class Person
{
    public string Name { get; }

    public Person() : this("Neznámý") { }          // řetězení konstruktorů
    public Person(string name) { Name = name; }
}

sealed class Student : Person { }

public static class Priklad
{
    public const string Popis = "Další možnosti (dedicnost-1.md)";

    public static async Task Spustit()
    {
        // class Doktorand : Student { }   // chyba kompilace, Student je zapečetěný
    }
}
