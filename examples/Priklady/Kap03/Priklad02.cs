// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „Základní stavba programu“
// Zdroj: basics/jazyk-c.md
namespace Kap03.Priklad02
{
    // V kapitole má metoda název Main a ocitá se v programu jako vstupní bod;
    // vstupní bod je v tomto projektu jen jeden (Program.cs), proto zde metoda nese název Run.
    namespace FirstProgram
    {
        class Program
        {
            public static void Run(string[] args)
            {
                Console.WriteLine("Ahoj, světe");
            }
        }
    }

    public static class Priklad
    {
        public const string Popis = "Základní stavba programu (jazyk-c.md)";

        public static async Task Spustit()
        {
            FirstProgram.Program.Run(Array.Empty<string>());
        }
    }
}
