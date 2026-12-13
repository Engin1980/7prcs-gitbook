// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Using declarations“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
namespace Kap14.Priklad41;

public static class Priklad
{
    public const string Popis = "Using declarations, srovnání s blokem (specificke-konstrukce-c-rozsireni.md)";

    // s blokem: prostředek se uvolní na konci bloku
    public static void ReadFirstLine()
    {
        using (var file = new StreamReader("data.txt"))
        {
            Console.WriteLine(file.ReadLine());
        }   // zde se soubor uzavře
    }

    // bez bloku: prostředek se uvolní na konci metody
    public static void ReadFirstLineShort()
    {
        using var file = new StreamReader("data.txt");
        Console.WriteLine(file.ReadLine());
    }   // zde se soubor uzavře

    public static async Task Spustit()
    {
        File.WriteAllText("data.txt", "první řádek");
        ReadFirstLine();
        ReadFirstLineShort();
    }
}
