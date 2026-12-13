// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Jmenné prostory (namespace)“
// Zdroj: basics/jazyk-c.md
// starší zápis se složenými závorkami
namespace MyApp.Model
{
    class Student
    {
        public string Name { get; set; } = "";
    }
}

namespace Kap03.Priklad20
{
    public static class Priklad
    {
        public const string Popis = "Jmenné prostory (namespace) (jazyk-c.md)";

        public static async Task Spustit()
        {
            Console.WriteLine(typeof(MyApp.Model.Student).FullName);   // MyApp.Model.Student
        }
    }
}
