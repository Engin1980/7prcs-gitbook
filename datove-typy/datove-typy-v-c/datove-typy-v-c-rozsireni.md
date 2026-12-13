# Datové typy v C# - rozšíření

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](./) a není nezbytným minimem. Ukážeme si bezpečnější způsoby převodu textu na čísla, hlídání přetečení, neměnné typy, bitové operátory a příznakové výčty a rozdíl mezi porovnáním hodnot a porovnáním referencí.

## Konverze pomocí Convert a Parse (Convert, Parse)

Převod textu na číslo není přetypování, ale volání metody. Každý číselný typ má statickou metodu **`Parse`**, která text převede, například `int.Parse("42")` nebo `double.Parse("3,14")`. Třída **`Convert`** nabízí metody `ToInt32`, `ToDouble`, `ToString` a další, které umí převádět mezi různými typy včetně převodu z `null` na nulu.

```csharp
int a = int.Parse("42");
double b = Convert.ToDouble("2,5");     // závisí na kultuře, viz kapitolu o String
int c = Convert.ToInt32(3.7);           // 4, Convert zaokrouhluje
int d = (int)3.7;                       // 3, přetypování odřezává
```

Je dobré si všimnout rozdílu mezi `Convert.ToInt32(3.7)`, které číslo zaokrouhlí, a přetypováním `(int)3.7`, které odřízne desetinnou část. Pokud text nemá správný formát, vyvolá `Parse` výjimku `FormatException`.

## TryParse a bezpečná konverze (TryParse)

Vstup od uživatele nemůžeme považovat za správný. Metoda **`TryParse`** proto výjimku nevyvolává a místo toho vrací `bool`, zda se převod podařil, a výsledek předá přes výstupní parametr `out`.

```csharp
Console.Write("Zadejte věk: ");
string? input = Console.ReadLine();

if (int.TryParse(input, out int age))
{
    Console.WriteLine($"Za rok vám bude {age + 1}.");
}
else
{
    Console.WriteLine("Zadaný text není číslo.");
}
```

Proměnná `age` je deklarována přímo v hlavičce volání. Pokud převod selže, obsahuje hodnotu `0` a my na to reagujeme větví `else`. Výjimkám se budeme věnovat v samostatné kapitole, ale u vstupů od uživatele je `TryParse` vhodnější volbou, protože neplatný vstup je očekávaný případ, nikoli výjimečná chyba.

{% hint style="info" %}
Metoda `TryParse` je postavena na výstupním parametru. Tato problematika je vysvětlena v [specificke-konstrukce-c](../../techniky/specificke-konstrukce-c/ "mention").
{% endhint %}

## Checked a unchecked konverze (checked, unchecked)

Jak jsme viděli v základní části, přetečení celočíselného typu se standardně neohlásí. Blok nebo výraz označený **`checked`** způsobí, že přetečení vyvolá výjimku `OverflowException`. Opačné chování zajišťuje `unchecked`.

```csharp
int large = int.MaxValue;

try
{
    int result = checked(large + 1);
}
catch (OverflowException)
{
    Console.WriteLine("Došlo k přetečení.");
}
```

Kontrolu lze zapnout pro celý projekt vlastností `CheckForOverflowUnderflow` v souboru `.csproj`. Kontrola přetečení zpomaluje výpočet, a proto je ve výchozím stavu vypnutá.

## Immutable datové typy

**Neměnný** (_immutable_) typ je takový, jehož objekt se po vytvoření nezmění. Jakákoli „změna“ vytvoří nový objekt. Příkladem je `string` nebo `DateTime`. Neměnnost zjednodušuje uvažování o programu, protože hodnotu nikdo nemůže nečekaně upravit, a umožňuje bezpečné sdílení objektu mezi více místy programu. Vlastní neměnný typ vytvoříme tak, že všechna pole označíme `readonly` a vlastnosti necháme jen pro čtení, případně `init`.

```csharp
class Point
{
    public int X { get; }
    public int Y { get; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public Point ShiftX(int dx) => new Point(X + dx, Y);   // vrací nový objekt
}
```

Metoda `ShiftX` nezmění původní bod, ale vrátí nový. K neměnným typům se vrátíme u záznamů (`record`) [record.md](../record.md "mention").

## Bitové operátory

**Bitové operátory** pracují s jednotlivými bity celých čísel. Jde o `&` (bitové AND), `|` (OR), `^` (XOR), `~` (negace) a posuny `<<` a `>>`. Používají se při práci s příznaky, nízkoúrovňovými protokoly, maskami nebo při optimalizacích.

```csharp
int a = 0b1100;             // 12
int b = 0b1010;             // 10
Console.WriteLine(a & b);   // 8  (0b1000)
Console.WriteLine(a | b);   // 14 (0b1110)
Console.WriteLine(a ^ b);   // 6  (0b0110)
Console.WriteLine(a << 1);  // 24, posun doleva odpovídá násobení dvěma
```

Předpona `0b` označuje dvojkový zápis čísla. Nezaměňujme bitové `&` a `|` s logickými `&&` a `||`, které pracují s hodnotami `bool` a vyhodnocují se zkráceně.

## Výčtové typy s příznaky (Flags)

Výčet s atributem **`[Flags]`** dovoluje kombinovat více hodnot současně. Jednotlivé hodnoty musí být mocniny dvojky, aby každá zabírala jiný bit, a kombinují se bitovým operátorem `|`.

```csharp
[Flags]
enum Permissions
{
    None = 0,
    Read = 1,
    Write = 2,
    StartedAt = 4
}

Permissions p = Permissions.Read | Permissions.Write;
Console.WriteLine(p);                         // Read, Write
Console.WriteLine(p.HasFlag(Permissions.Write));    // True
p &= ~Permissions.Write;                            // odebrání příznaku
Console.WriteLine(p);                         // Read
```

Příznak přidáme operátorem `|`, odebereme operátorem `& ~` a ověříme metodou `HasFlag`. Díky atributu `[Flags]` výpis kombinace (například při výstupu na konzoli) zobrazí všechny názvy.

## Životní cyklus objektu, správa paměti a Garbage Collector

Objekty referenčních typů vznikají operátorem `new` a o jejich uvolnění se stará Garbage Collector, jak jsme popsali v kapitole [Představení .NET](../../basics/predstaveni-.net/). Hodnotové typy deklarované jako lokální proměnné zanikají s koncem bloku, ve kterém jsou deklarovány.

## Value equality a reference equality

Při porovnání objektů rozlišujeme dva pojmy.&#x20;

* **Rovnost hodnot** (_value equality_) znamená, že objekty obsahují stejná data.&#x20;
* **Rovnost referencí** (_reference equality_) znamená, že jde o tentýž objekt v paměti.&#x20;

U hodnotových typů porovnávání pomocí `==` srovnává hodnoty. U tříd se standardně srovnávají reference, pokud typ neurčí jinak, takže dva různé objekty se shodnými daty nejsou rovny. Typ `string` je výjimkou, protože má operátor `==` předefinovaný tak, že porovnává obsah.

```csharp
class Person { public string Name { get; set; } = ""; }

var o1 = new Person { Name = "Eva" };
var o2 = new Person { Name = "Eva" };
var o3 = o1;

Console.WriteLine(o1 == o2);                   // False, různé objekty
Console.WriteLine(o1 == o3);                   // True, stejná reference
Console.WriteLine(ReferenceEquals(o1, o2));    // False
Console.WriteLine(o1.Equals(o2));              // False, výchozí Equals srovnává reference
```

Aby třída porovnávala podle obsahu, musíme v ní přepsat metodu `Equals` (a spolu s ní `GetHashCode`) nebo použít záznam `record`, který rovnost hodnot zajišťuje automaticky. Více o tom v kapitole o záznamech [record.md](../record.md "mention").

## Shrnutí

Text na číslo převádíme metodou `Parse` nebo třídou `Convert`, přičemž `Convert` zaokrouhluje a přetypování odřezává. U nespolehlivých vstupů používáme bezpečné `TryParse`, které nevyvolá výjimku. Přetečení celých čísel lze hlídat pomocí `checked`. **Neměnné** typy se po vytvoření nemění, což zjednodušuje práci s nimi. **Bitové operátory** `&`, `|`, `^`, `~`, `<<` a `>>` pracují s jednotlivými bity a využívají je výčty s atributem `[Flags]` pro kombinaci příznaků. Životní cyklus objektů řídí Garbage Collector. Nakonec je třeba rozlišovat **rovnost hodnot** a **rovnost referencí**: třídy se standardně porovnávají podle referencí, a pokud potřebujeme porovnání podle obsahu, přepíšeme `Equals` nebo použijeme `record`.
