# Práce se soubory - rozšíření

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](./) a není nezbytným minimem. Ukážeme si další typy proudů, binární data, asynchronní práci se soubory, sledování změn ve složce, kódování textu, ukládání do JSON a zásady bezpečné práce. Ukázky předpokládají naimportované `System.IO`.

## Abstraktní třída Stream a její odvozené typy

**`Stream`** je abstraktní základní třída všech proudů. Poskytuje společné metody `Read`, `Write`, `Seek` a `Flush` a vlastnosti `CanRead`, `CanWrite`, `CanSeek`, `Length` a `Position`. Konkrétní proudy se liší tím, kde se data nacházejí: `FileStream` (soubor), `MemoryStream` (paměť), `NetworkStream` (síť) nebo `GZipStream` (komprese).&#x20;

Vztahy mezi nejběžnějšími potomky třídy `Stream` ukazuje následující diagram. Proudy `GZipStream`, `DeflateStream`, `BrotliStream`, `CryptoStream` a `BufferedStream` nepracují s vlastním zdrojem dat, ale **obalují jiný proud**, do kterého komprimovaná, šifrovaná nebo bufferovaná data předávají.

```mermaid
classDiagram
    direction TB
    class Stream {
        <<abstract>>
        +Read()
        +Write()
        +Seek()
        +Flush()
    }
    Stream <|-- FileStream
    Stream <|-- MemoryStream
    Stream <|-- NetworkStream
    Stream <|-- PipeStream
    Stream <|-- BufferedStream
    Stream <|-- GZipStream
    Stream <|-- DeflateStream
    Stream <|-- BrotliStream
    Stream <|-- CryptoStream
    GZipStream o-- Stream : obaluje
    BufferedStream o-- Stream : obaluje
    CryptoStream o-- Stream : obaluje
```

Díky polymorfismu lze psát metody, které přijmou libovolný `Stream`, a pracovat tak se všemi zdroji stejně.

```csharp
static void ZapisPozdrav(Stream cil)
{
    using var zapis = new StreamWriter(cil, leaveOpen: true);
    zapis.Write("Ahoj");
}

using var soubor = File.Create("pozdrav.txt");
ZapisPozdrav(soubor);
```

Metoda `ZapisPozdrav` nezáleží na tom, zda zapisujeme do souboru, paměti, nebo do sítě.

## MemoryStream

**`MemoryStream`** je proud, který ukládá data v **paměti** místo na disku. Hodí se pro dočasná data, testy nebo pro situace, kdy API vyžaduje proud, ale my máme data v poli bajtů.

```csharp
using var pamet = new MemoryStream();
using (var zapis = new StreamWriter(pamet, leaveOpen: true))
{
    zapis.Write("Text v paměti");
}

pamet.Position = 0;                            // přetočíme na začátek
using var cteni = new StreamReader(pamet);
Console.WriteLine(cteni.ReadToEnd());          // Text v paměti
```

Po zápisu je pozice na konci, proto ji před čtením vracíme na začátek.

## BufferedStream

**`BufferedStream`** přidává k jinému proudu vyrovnávací paměť (_buffer_), takže se data čtou a zapisují po větších blocích, ne po malých kouscích. Zrychlí tím operace s mnoha malými čteními, například po jednotlivých bajtech. `FileStream` a `StreamReader` už vlastní buffer mají, takže `BufferedStream` potřebujeme vzácně.

## BinaryReader a BinaryWriter

Třídy **`BinaryWriter`** a **`BinaryReader`** zapisují a čtou **binární data** základních typů (`int`, `double`, `bool`, `string`) ve stejném pořadí, v jakém byla zapsána. Výsledný soubor je kompaktní, ale není čitelný člověkem.

## Čtení a zápis binárních dat

```csharp
using (var w = new BinaryWriter(File.Create("cisla.bin")))
{
    w.Write(42);
    w.Write(3.14);
    w.Write("Eva");
}

using (var r = new BinaryReader(File.OpenRead("cisla.bin")))
{
    int a = r.ReadInt32();         // musí se číst ve stejném pořadí a typech
    double b = r.ReadDouble();
    string c = r.ReadString();
    Console.WriteLine($"{a}, {b}, {c}");   // 42, 3,14, Eva
}
```

Při čtení musíme použít stejné typy ve stejném pořadí, jinak dostaneme nesmyslná data. Pro výměnu dat mezi různými programy je proto vhodnější standardní formát, například JSON.

## Asynchronní operace se soubory

Čtení a zápis souborů jsou operace, na které program čeká. V aplikacích s grafickým rozhraním nebo na serveru proto používáme asynchronní varianty s příponou `Async`, jak bude představeno v kapitole o asynchronním programování [asynchronni-programovani](../../techniky/asynchronni-programovani/ "mention")

### File.ReadAllTextAsync a File.WriteAllTextAsync

```csharp
await File.WriteAllTextAsync("zprava.txt", "Ahoj z asynchronního kódu");
string text = await File.ReadAllTextAsync("zprava.txt");
Console.WriteLine(text);

using var cteni = new StreamReader("zprava.txt");
string? radek = await cteni.ReadLineAsync();
```

Existují také `ReadAllLinesAsync`, `AppendAllTextAsync` a `StreamWriter.WriteLineAsync`. Metodám lze předat `CancellationToken` pro předčasné ukončení.

## FileSystemWatcher

**`FileSystemWatcher`** sleduje změny v souborovém systému: vytvoření, změnu, přejmenování a smazání souborů v určené složce. Reaguje na ně pomocí **událostí**, viz [delegati-a-udalosti](../../techniky/delegati-a-udalosti/ "mention")

```csharp
using var sledovac = new FileSystemWatcher("data", "*.txt");
sledovac.Created += (s, e) => Console.WriteLine($"Nový soubor: {e.Name}");
sledovac.Changed += (s, e) => Console.WriteLine($"Změněn: {e.Name}");
sledovac.EnableRaisingEvents = true;

Console.ReadLine();    // program běží, dokud nestiskneme Enter
```

Jedna změna souboru může vyvolat událost vícekrát, protože operační systém hlásí několik dílčích změn, s čímž je třeba při zpracování počítat.

## Práce s cestami, relativními a absolutními adresami

**Absolutní cesta** určuje umístění od kořene disku (`C:\Data\a.txt`), **relativní cesta** je vztažená k pracovnímu adresáři programu (`data\a.txt`). Absolutní cestu k relativní získáme metodou `Path.GetFullPath`. Pro uložení dat aplikace se vyplatí použít speciální složky systému, například `Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)`, místo pevně zapsaných cest.

```csharp
Console.WriteLine(Path.GetFullPath("data.txt"));
string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
string nastaveni = Path.Combine(appData, "MojeAplikace", "nastaveni.json");
Console.WriteLine(nastaveni);
```

## Práce s metadaty souborů

Metadata souboru (velikost, časy vytvoření a změny, atributy) čteme pomocí `FileInfo` nebo metod třídy `File`.

```csharp
var info = new FileInfo("pozdrav.txt");
Console.WriteLine(info.Length);                         // velikost v bajtech
Console.WriteLine(info.CreationTime);                   // čas vytvoření
Console.WriteLine(info.IsReadOnly);                     // jen pro čtení?
Console.WriteLine(File.GetLastWriteTime("pozdrav.txt"));
```

## Kódování znaků (Encoding, UTF-8)

Text se v souboru ukládá jako bajty a **kódování** (_encoding_) určuje, jak se znaky převádějí na bajty. Výchozím a doporučeným kódováním v .NET je **UTF-8**, které pokryje všechny jazyky a je kompatibilní s ASCII. Starší soubory ve Windows mohou používat například `windows-1250`. Pokud soubor čteme ve špatném kódování, objeví se místo českých znaků nesmyslné symboly. Kódování uvedeme jako parametr.

```csharp
using System.Text;

File.WriteAllText("a.txt", "Příliš žluťoučký kůň", Encoding.UTF8);
string text = File.ReadAllText("a.txt", Encoding.UTF8);
Console.WriteLine(text);
```

## Serializace a deserializace JSON

**Serializace** je převod objektu na text nebo bajty, které lze uložit nebo přenést, **deserializace** je zpětný převod. Formát **JSON** je textový, čitelný a široce podporovaný.

### System.Text.Json

Knihovna **`System.Text.Json`** je standardní součástí .NET a nabízí třídu `JsonSerializer`.

```csharp
using System.Text.Json;

var osoba = new Osoba("Eva", 30);
var moznosti = new JsonSerializerOptions { WriteIndented = true };

string json = JsonSerializer.Serialize(osoba, moznosti);
File.WriteAllText("osoba.json", json);

string nacteny = File.ReadAllText("osoba.json");
Osoba? zpet = JsonSerializer.Deserialize<Osoba>(nacteny);
Console.WriteLine(zpet?.Jmeno);   // Eva

record Osoba(string Jmeno, int Vek);
```

Výsledek v souboru vypadá takto:

```json
{
  "Jmeno": "Eva",
  "Vek": 30
}
```

Seznam objektů serializujeme stejně, ať jde o `List<Osoba>` nebo pole. Při deserializaci špatně utvořeného JSON vznikne `JsonException`, proto ji ošetříme.

Pro formát **XML** nabízí .NET třídu `XmlSerializer` ze jmenného prostoru `System.Xml.Serialization`, která je součástí základní knihovny a nevyžaduje instalaci balíčku. Typ, který serializujeme, musí mít veřejný konstruktor bez parametrů a veřejné vlastnosti, takže poziční `record` jako v ukázce výše se nehodí.

```csharp
using System.Xml.Serialization;

var clovek = new Clovek { Jmeno = "Eva", Vek = 30 };
var serializer = new XmlSerializer(typeof(Clovek));

using (var zapis = new StreamWriter("clovek.xml"))
{
    serializer.Serialize(zapis, clovek);
}

using var cteni = new StreamReader("clovek.xml");
Clovek? nacteny = (Clovek?)serializer.Deserialize(cteni);
Console.WriteLine(nacteny?.Jmeno);   // Eva

public class Clovek
{
    public string Jmeno { get; set; } = "";
    public int Vek { get; set; }
}
```

Soubor `clovek.xml` pak obsahuje kořenový prvek s názvem typu (včetně deklarací jmenných prostorů, které `XmlSerializer` přidává sám) a pro každou vlastnost jeden vnořený prvek:

```xml
<?xml version="1.0" encoding="utf-8"?>
<Clovek xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema">
  <Jmeno>Eva</Jmeno>
  <Vek>30</Vek>
</Clovek>
```

Tvar XML můžeme ovlivnit atributy `XmlElement`, `XmlAttribute` nebo `XmlIgnore`. Oproti JSON je XML delší, ale používá se u starších systémů, konfiguračních souborů a ve výměně dat, kde je vyžadováno schéma. Pro nový projekt je zpravidla jednodušší JSON. Podrobnosti najdeme v [dokumentaci k serializaci XML](https://learn.microsoft.com/cs-cz/dotnet/standard/serialization/introducing-xml-serialization).

## Bezpečnost při práci se soubory

Pokud cesta k souboru pochází od uživatele nebo z vnějšího zdroje, může obsahovat sekvence `..\`, které vedou mimo zamýšlenou složku (_path traversal_). Takový vstup nesmíme slepě použít. Cestu zkontrolujeme například porovnáním s povolenou složkou po převodu na absolutní cestu. Další zásady: soubory s uživatelskými daty neukládáme do složky programu, dočasné soubory vytváříme pomocí `Path.GetTempFileName()` a nezapisujeme do nich citlivé údaje bez ochrany.

```csharp
static string BezpecnaCesta(string zakladni, string pozadovana)
{
    string cela = Path.GetFullPath(Path.Combine(zakladni, pozadovana));
    if (!cela.StartsWith(Path.GetFullPath(zakladni)))
        throw new UnauthorizedAccessException("Cesta vede mimo povolenou složku.");
    return cela;
}
```

## Přístupová práva a oprávnění

Operační systém omezuje, kdo smí soubory číst, zapisovat a spouštět. Pokud nemá proces oprávnění, vyvolá se `UnauthorizedAccessException`. Programy by měly vyžadovat jen nejnutnější práva a zapisovat jen do složek, které jsou k tomu určeny, například do složky aplikačních dat uživatele. Atributy lze měnit například vlastností `File.SetAttributes`, podrobná oprávnění na Windows se spravují přes ACL a na Linuxu přes příkaz `chmod`.

## Zpracování velkých souborů a streamování dat

Metody `ReadAllText` a `ReadAllLines` načtou celý soubor do paměti, takže u souborů o velikosti stovek megabajtů mohou způsobit nedostatek paměti. **Streamování** znamená zpracovávat data postupně po částech. Pro řádky je to `File.ReadLines`, které čte líně, nebo `StreamReader`.

```csharp
int pocet = 0;
foreach (string radek in File.ReadLines("velky.log"))
{
    if (radek.Contains("ERROR")) pocet++;
}
Console.WriteLine(pocet);
```

V jednu chvíli je v paměti jen aktuální řádek, takže velikost souboru nehraje roli.

## IDisposable a IAsyncDisposable

Rozhraní **`IDisposable`** s metodou `Dispose` slouží k uvolňování prostředků mimo správu Garbage Collectoru: soubory, spojení, systémové objekty. Příkaz `using` metodu zavolá automaticky. Rozhraní **`IAsyncDisposable`** s metodou `DisposeAsync` je jeho asynchronní obdoba pro prostředky, jejichž uvolnění je pomalé, například zápis zbylých dat. Použijeme jej zápisem `await using`.

```csharp
await using var zapis = new StreamWriter("log.txt");
await zapis.WriteLineAsync("Zpráva");
// na konci bloku se zavolá DisposeAsync a data se dopíšou
```

Vlastní třída, která drží prostředek, implementuje `IDisposable` a v metodě `Dispose` jej uvolní.

## Shrnutí

Typ **`Stream`** je společný základ proudů, `MemoryStream` pracuje v paměti a `BufferedStream` přidává vyrovnávací paměť. **`BinaryReader`** a **`BinaryWriter`** ukládají binární data ve stejném pořadí, v jakém byla zapsána. Asynchronní metody `ReadAllTextAsync` a `WriteAllTextAsync` nezdržují vlákno. **`FileSystemWatcher`** upozorňuje událostmi na změny ve složce. U cest rozlišujeme relativní a absolutní a metadata získáváme z `FileInfo`. Výchozím kódováním je **UTF-8**. **`System.Text.Json`** umožňuje serializovat objekty do JSON a zpět. U cest od uživatele hlídáme **path traversal** a respektujeme přístupová práva. Velké soubory zpracováváme po částech, například pomocí `File.ReadLines`, a prostředky uvolňujeme pomocí `IDisposable` a `IAsyncDisposable`.
