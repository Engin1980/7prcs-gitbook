// Spouštěč ukázek ke kurzu. Každá ukázka je samostatný soubor KapXX/PrikladYY.cs
// a odpovídá bloku kódu v příslušné kapitole.
//
//   dotnet run                      vypíše seznam všech ukázek
//   dotnet run -- 5 3               spustí ukázku Kap05/Priklad03
//   dotnet build                    ověří, že se všechny ukázky přeloží
//
// Ukázky se nikdy nespouštějí hromadně: některé čekají na vstup z klávesnice
// nebo na událost. Ukázky pracující se soubory se spouštějí v dočasné složce,
// aby nezasahovaly do repozitáře.

using System.Reflection;
using System.Text.RegularExpressions;

var ukazky = Assembly.GetExecutingAssembly().GetTypes()
    .Where(t => t.Name == "Priklad" && t.Namespace is not null && Regex.IsMatch(t.Namespace, @"^Kap\d+\.Priklad\d+$"))
    .Select(t =>
    {
        var m = Regex.Match(t.Namespace!, @"^Kap(\d+)\.Priklad(\d+)$");
        return (Kapitola: int.Parse(m.Groups[1].Value),
                Cislo: int.Parse(m.Groups[2].Value),
                Popis: (string)t.GetField("Popis")!.GetRawConstantValue()!,
                Typ: t);
    })
    .OrderBy(u => u.Kapitola).ThenBy(u => u.Cislo)
    .ToList();

if (args.Length != 2
    || !int.TryParse(args[0], out int kapitola)
    || !int.TryParse(args[1], out int cislo))
{
    Console.WriteLine("Použití: dotnet run -- <kapitola> <číslo ukázky>\n");
    int posledni = -1;
    foreach (var u in ukazky)
    {
        if (u.Kapitola != posledni)
        {
            Console.WriteLine($"\nKapitola {u.Kapitola}");
            posledni = u.Kapitola;
        }
        Console.WriteLine($"  {u.Kapitola,2} {u.Cislo,2}  {u.Popis}");
    }
    return;
}

var vybrana = ukazky.FirstOrDefault(u => u.Kapitola == kapitola && u.Cislo == cislo);
if (vybrana.Typ is null)
{
    Console.WriteLine("Taková ukázka neexistuje.");
    return;
}

string pracovni = Path.Combine(Path.GetTempPath(), "priklady-kurz");
Directory.CreateDirectory(pracovni);
Directory.SetCurrentDirectory(pracovni);

Console.WriteLine($"--- {vybrana.Popis} (pracovní složka: {pracovni}) ---");
var uloha = (Task)vybrana.Typ.GetMethod("Spustit")!.Invoke(null, null)!;
await uloha;
