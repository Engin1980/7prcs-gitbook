// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Jmenné prostory (namespace)“
// Zdroj: basics/jazyk-c.md
// V kapitole: namespace MyApp.Model; (moderní zápis, platí pro celý soubor)
// Zde se jmenný prostor jmenuje podle příkladu, aby se ukázky nepletly.
namespace Kap03.Priklad19;

class Student
{
    public string Name { get; set; } = "";
}

public static class Priklad
{
    public const string Popis = "Jmenné prostory (namespace) (jazyk-c.md)";

    public static async Task Spustit()
    {
        Console.WriteLine(typeof(Student).FullName);   // Kap03.Priklad19.Student
    }
}
