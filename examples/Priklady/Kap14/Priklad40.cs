// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Using declarations“
// Zdroj: techniky/specificke-konstrukce-c/specificke-konstrukce-c-rozsireni.md
namespace Kap14.Priklad40;

public static class Priklad
{
    public const string Popis = "Using declarations (specificke-konstrukce-c-rozsireni.md)";

    public static void PrintIt()
    {
        using var file = new StreamReader("data.txt");
        Console.WriteLine(file.ReadLine());
        // soubor se uvolní na konci bloku
    }
    // zde již proměnná "file" neexistuje a připojený soubor je korektně uzavřen

    public static async Task Spustit()
    {
        File.WriteAllText("data.txt", "první řádek");
        PrintIt();
    }
}
