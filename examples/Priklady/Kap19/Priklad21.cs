// Ukázka z kapitoly „Práce se soubory“, oddíl „System.Text.Json“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace Kap19.Priklad21;

public class Human
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
}

public static class Priklad
{
    public const string Popis = "System.Text.Json";

    public static async Task Spustit()
    {
        var human = new Human { Name = "Eva", Age = 30 };
        var serializer = new XmlSerializer(typeof(Human));

        using (var writer = new StreamWriter("clovek.xml"))
        {
            serializer.Serialize(writer, human);
        }

        using var reader = new StreamReader("clovek.xml");
        Human? loaded = (Human?)serializer.Deserialize(reader);
        Console.WriteLine(loaded?.Name);   // Eva
    }
}
