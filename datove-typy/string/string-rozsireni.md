# String - Extended

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](README.md) a není nezbytným minimem. Ukážeme si, jak řídit způsob porovnávání řetězců, jak se na něj dívá kultura, a jak podrobněji formátovat text a čísla. Ukázky předpokládají, že je na začátku souboru uvedeno `using System.Globalization;`.

## StringComparison

Výčet **`StringComparison`** určuje, jak se řetězce porovnávají. Hodnota `Ordinal` porovnává znaky podle jejich číselné hodnoty, je nejrychlejší a nezávislá na kultuře. Hodnota `OrdinalIgnoreCase` totéž ignoruje velikost písmen. Hodnoty `CurrentCulture` a `InvariantCulture` navíc respektují jazyková pravidla. Pokud neurčíme jinak, použije se u některých metod kulturně citlivé porovnání a u jiných ordinální, což je zdrojem nečekaných výsledků. Proto doporučujeme způsob porovnání zadávat vždy výslovně.

```csharp
string a = "soubor.TXT";
Console.WriteLine(a.EndsWith(".txt"));                                  // False
Console.WriteLine(a.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)); // True
Console.WriteLine(a.IndexOf("TXT", StringComparison.Ordinal));          // 7
```

Pro technické texty, jako jsou přípony souborů, klíče a identifikátory, volíme `Ordinal` nebo `OrdinalIgnoreCase`. Pro text zobrazovaný uživateli, například řazení jmen, použijeme porovnání s ohledem na kulturu.

## Porovnávání řetězců s ohledem na kulturu

Různé jazyky mají různé řazení písmen. V češtině je například „ch“ samostatné písmeno, které se řadí za „h“, a v turečtině se jinak chovají písmena „i“ a „İ“. Kulturně citlivé porovnání (`StringComparison.CurrentCulture`) tato pravidla dodržuje, ordinální porovnání ne.

```csharp
string[] slova = { "cena", "chata", "hora", "dům" };

Array.Sort(slova, StringComparer.Ordinal);
Console.WriteLine(string.Join(", ", slova));   // cena, chata, dům, hora

Array.Sort(slova, StringComparer.Create(new CultureInfo("cs-CZ"), false));
Console.WriteLine(string.Join(", ", slova));   // cena, dům, hora, chata
```

První řazení se řídí číselnými hodnotami znaků, druhé českou abecedou, ve které se „chata“ řadí až za „hora“. Aby byla aplikace předvídatelná, musíme vždy vědět, které z porovnání potřebujeme.

## Formátovací řetězce

Vedle jednoduchých formátů z hlavní části existují **vlastní formátovací řetězce**, které umožňují přesně určit podobu čísla pomocí zástupných znaků: `0` je povinná číslice, `#` volitelná a `.` desetinný oddělovač. Pro standardní formáty slouží písmena `C` (měna), `D` (celé číslo), `E` (vědecký zápis), `F` (pevný počet desetinných míst), `N` (tisíce) a `P` (procenta).

```csharp
double x = 1234.5;
Console.WriteLine(x.ToString("C"));          // 1 234,50 Kč (v české kultuře)
Console.WriteLine(x.ToString("0000.00"));    // 1234,50
Console.WriteLine(x.ToString("#,##0.0"));    // 1 234,5
Console.WriteLine(42.ToString("D5"));        // 00042
Console.WriteLine(string.Format("{0} + {1} = {2}", 1, 2, 3));   // 1 + 2 = 3
```

Metoda `string.Format` je starším ekvivalentem interpolace, kde se pořadí hodnot určuje čísly zástupných míst. Interpolace je dnes čitelnější, ale `Format` se hodí, pokud je šablona textu uložena zvlášť, například v souboru s překlady.

## Verbatim string literals

**Verbatim literál** `@"..."` ignoruje escape sekvence a může obsahovat zalomení řádku. Uvozovku v něm zapíšeme zdvojením (`""`). Hodí se pro cesty k souborům, regulární výrazy a víceřádkové texty.

```csharp
string cesta = @"C:\Users\Eva\Dokumenty";
string citat = @"Řekla: ""Ahoj""";
Console.WriteLine(citat);   // Řekla: "Ahoj"
```

## Raw string literals

**Raw literál** je ohraničen alespoň třemi uvozovkami a nevyžaduje žádné escape sekvence ani zdvojení. Pokud potřebujeme uvnitř vložit sekvenci tří uvozovek, použijeme na hranicích čtyři. Odsazení se řídí pozicí uzavírací trojice uvozovek, takže jej není nutné ve výsledném textu ručně odstraňovat. Při kombinaci s interpolací určuje počet znaků `$` počet složených závorek potřebných k otevření výrazu.

```csharp
string jmeno = "Eva";
string json = $$"""
    {
        "jmeno": "{{jmeno}}",
        "aktivni": true
    }
    """;
Console.WriteLine(json);
```

Dvojité `$$` znamená, že výraz se vkládá dvojicí složených závorek `{{ }}`, zatímco jednoduché složené závorky jsou běžný text. Právě to se hodí u JSON.

## CultureInfo a lokalizace textu

**`CultureInfo`** reprezentuje jazykové a regionální nastavení: oddělovač desetinných míst, formát data, měnu nebo pravidla řazení. Aplikace běžně používá kulturu operačního systému, ale můžeme ji zvolit i explicitně. Pro formáty, které mají být stejné na všech počítačích (soubory, komunikace mezi systémy), použijeme `CultureInfo.InvariantCulture`.

```csharp
double cislo = 1234.56;
var cs = new CultureInfo("cs-CZ");
var en = new CultureInfo("en-US");

Console.WriteLine(cislo.ToString("N2", cs));                       // 1 234,56
Console.WriteLine(cislo.ToString("N2", en));                       // 1,234.56
Console.WriteLine(cislo.ToString(CultureInfo.InvariantCulture));   // 1234.56

double zpet = double.Parse("1234.56", CultureInfo.InvariantCulture);
```

Při zpracování textu čteného z datových souborů je proto vždy vhodné kulturu uvést, jinak program může na počítači s jiným nastavením selhat. Příklad: `double.Parse("1234.56")` skončí chybou v prostředí, kde je oddělovačem čárka.

## Shrnutí

**`StringComparison`** určuje způsob porovnání textu a doporučujeme jej uvádět výslovně: `Ordinal` pro technické texty, kulturní porovnání pro zobrazovaný text. **Kulturně citlivé porovnání** respektuje pravidla jazyka, například pořadí písmen v češtině. **Formátovací řetězce** umožňují přesně řídit zápis čísel, měny a procent, a to standardními písmeny i vlastními vzory. **Verbatim** a **raw** literály zjednodušují zápis cest a strukturovaného textu. **`CultureInfo`** určuje jazyková pravidla a `InvariantCulture` zajišťuje stejný formát na všech počítačích.
