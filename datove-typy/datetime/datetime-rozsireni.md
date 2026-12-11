# DateTime - Extended

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](README.md) a není nezbytným minimem. Ukážeme si, že hodnota `DateTime` nemusí vždy znamenat totéž, jak pracovat s UTC a časovými pásmy, jak funguje `DateTimeOffset` a jak přesně parsovat text. Ukázky předpokládají `using System.Globalization;`.

## DateTimeKind

Struktura `DateTime` nese informaci o tom, jak má být její hodnota chápána: vlastnost **`Kind`** nabývá hodnot `Local` (místní čas), `Utc` (světový čas) nebo `Unspecified` (neurčeno). Hodnotu vytvořenou konstruktorem bez dalšího parametru má `Kind` nastaven na `Unspecified`. Právě tato „nevyslovená“ hodnota bývá zdrojem chyb, protože se z ní nepozná, zda jde o místní čas, nebo UTC.

```csharp
var a = new DateTime(2025, 3, 14, 9, 0, 0);
var b = new DateTime(2025, 3, 14, 9, 0, 0, DateTimeKind.Utc);

Console.WriteLine(a.Kind);                 // Unspecified
Console.WriteLine(b.Kind);                 // Utc
Console.WriteLine(DateTime.Now.Kind);      // Local
```

Při porovnání a odečítání `DateTime` se hodnota `Kind` **neuvažuje**. Hodnoty vyjádřené v různých časech tak lze nechtěně porovnat jako stejné.

## UTC a lokální čas

**UTC** (*Coordinated Universal Time*) je světový čas bez posunů a letního času. Zatímco místní čas se liší podle místa, UTC je stejné všude. Doporučuje se **ukládat a přenášet čas v UTC** a na místní čas převádět až při zobrazení uživateli. Převody provádíme metodami `ToUniversalTime` a `ToLocalTime`.

```csharp
DateTime utc = DateTime.UtcNow;
DateTime mistni = utc.ToLocalTime();

Console.WriteLine(utc.ToString("HH:mm"));      // např. 08:30
Console.WriteLine(mistni.ToString("HH:mm"));   // např. 09:30 (v zimě v ČR)
```

Metody převodu správně fungují jen u hodnot s určeným `Kind`; pro `Unspecified` se předpokládá místní čas.

## DateTimeOffset

Struktura **`DateTimeOffset`** uchovává společně s datem a časem i **posun vůči UTC**, takže jednoznačně určuje okamžik v čase. Je vhodnější než `DateTime` pro časy, které se ukládají nebo přenášejí mezi systémy. Dá se z ní vždy zjistit odpovídající UTC čas a není nutné řešit nejednoznačnost `Kind`.

```csharp
var t = new DateTimeOffset(2025, 3, 14, 9, 0, 0, TimeSpan.FromHours(1));

Console.WriteLine(t);                  // 14.03.2025 9:00:00 +01:00
Console.WriteLine(t.UtcDateTime);      // 14.03.2025 8:00:00
Console.WriteLine(t.Offset);           // 01:00:00

var ted = DateTimeOffset.Now;
```

Dva `DateTimeOffset` jsou si rovny, pokud označují stejný okamžik, i když mají různé posuny. Posun však neurčuje časové pásmo, protože neobsahuje pravidla pro letní čas.

## Časová pásma

**Časové pásmo** (*time zone*) definuje posun od UTC a pravidla pro přechod na letní čas v dané oblasti. Pracuje s ním třída **`TimeZoneInfo`**, která umožňuje převést čas mezi pásmy.

```csharp
var utc = new DateTime(2025, 7, 1, 12, 0, 0, DateTimeKind.Utc);

TimeZoneInfo praha = TimeZoneInfo.FindSystemTimeZoneById("Europe/Prague");
DateTime vPraze = TimeZoneInfo.ConvertTimeFromUtc(utc, praha);
Console.WriteLine(vPraze);   // 1.7.2025 14:00:00 (letní čas, UTC+2)
```

Identifikátory pásem se na Windows (`Central Europe Standard Time`) a Linuxu (`Europe/Prague`) historicky lišily; moderní .NET umí obě podoby převádět. Aktuální seznam pásem lze zjistit voláním `TimeZoneInfo.GetSystemTimeZones()`.

## Časové posuny a letní čas

Při přechodu na letní čas se hodiny jednou ročně posunou o hodinu dopředu, takže určitá hodina neexistuje, a podruhé o hodinu zpět, takže se hodina opakuje. Z toho plyne, že přičtení 24 hodin nemusí znamenat „stejný čas následující den“ a že některé místní časy jsou neplatné nebo nejednoznačné. Takové případy lze zjistit metodami `TimeZoneInfo.IsInvalidTime` a `IsAmbiguousTime`.

```csharp
var praha = TimeZoneInfo.FindSystemTimeZoneById("Europe/Prague");
var neexistujici = new DateTime(2025, 3, 30, 2, 30, 0);   // hodina při přechodu vynechána

Console.WriteLine(praha.IsInvalidTime(neexistujici));     // True
```

Nejbezpečnější je počítat v UTC, kde žádné skoky nenastávají, a na místní čas převádět až při výpisu.

## TryParse a TryParseExact

Obecný `TryParse` se snaží text interpretovat podle kultury a snese různé formáty. Pokud ale formát předem známe, je lepší použít **`TryParseExact`** s přesným vzorem, který neúmyslné výklady vylučuje.

```csharp
string text = "2025-03-14 09:30";

bool ok = DateTime.TryParseExact(
    text,
    "yyyy-MM-dd HH:mm",
    CultureInfo.InvariantCulture,
    DateTimeStyles.None,
    out DateTime vysledek);

Console.WriteLine(ok);                              // True
Console.WriteLine(vysledek.ToString("d.M.yyyy"));   // 14.3.2025
```

Pro textový zápis, který se předává mezi systémy, použijeme neutrální kulturu a pevný formát. Například text `03/04/2025` může být 3. dubna i 4. března, podle kultury.

## Přesnost a omezení reprezentace času

`DateTime` měří čas v tikách po 100 nanosekundách, ale systémové hodiny mají mnohem nižší rozlišení, často jednotky milisekund. Výsledek `DateTime.Now` proto není vhodný pro přesné měření dob. K tomu slouží třída `Stopwatch`. Dále je třeba pamatovat, že `DateTime` nepodporuje časy před rokem 1 ani po roce 9999 a že interně používá proleptický gregoriánský kalendář, tedy pravidla dnešního kalendáře uplatňuje i na historická data.

```csharp
using System.Diagnostics;

var sw = Stopwatch.StartNew();
Thread.Sleep(50);
sw.Stop();
Console.WriteLine(sw.ElapsedMilliseconds);   // přibližně 50
```

## Shrnutí

Vlastnost **`DateTimeKind`** určuje, zda je hodnota místní, UTC nebo neurčená, ale při porovnání se neuvažuje. Čas je vhodné **ukládat v UTC** a převádět jej až při zobrazení. **`DateTimeOffset`** uchovává i posun od UTC, a tak jednoznačně určuje okamžik. **Časová pásma** zajišťuje `TimeZoneInfo`, která řeší posuny včetně **letního času** s neexistujícími a nejednoznačnými časy. Pro pevně daný formát textu používáme **`TryParseExact`**. Nakonec jsme si řekli, že rozlišení systémových hodin je nižší než rozlišení typu a že pro měření používáme `Stopwatch`.
