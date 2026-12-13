# String

Text patří k nejčastěji zpracovávaným datům: jména, adresy, zprávy, soubory nebo vstup od uživatele. V C# slouží k jeho uložení datový typ **`string`**. Je to referenční typ se zvláštním chováním, které je dobré dobře znát. V této kapitole si ukážeme, čím se `string` vyznačuje, jak se deklarují a zapisují textové literály a jaké operace s řetězci provádíme: spojování, porovnávání, vyhledávání, získávání podřetězců, změnu velikosti písmen, odstraňování bílých znaků a dělení a spojování. Dále se podíváme na moderní zápisy řetězců (interpolace, _raw_ a _verbatim_ literály), formátování, escape sekvence a nakonec na to, že řetězce jsou neměnné, a jak s tím souvisí třída `StringBuilder`.

## Charakteristika datového typu String

Typ **`string`** (alias pro `System.String`) představuje posloupnost znaků v kódování UTF-16. Je to **referenční typ**, ale chová se v řadě ohledů jako hodnotový: operátor `==` porovnává obsah, nikoli odkazy, a hlavně je **neměnný** (_immutable_), jak si ukážeme na konci kapitoly. Délka textu se zjistí vlastností `Length` a k jednotlivým znakům se přistupuje indexem od nuly — stejně jako u pole (array).

```csharp
string text = "Ahoj";
Console.WriteLine(text.Length);   // 4
Console.WriteLine(text[0]);       // A
Console.WriteLine(text[^1]);      // j, poslední znak
```

Jednotlivý znak je typu `char`, zatímco celý text je `string`. Zápis `text[^1]` využívá operátor indexu od konce, který si podrobněji vysvětlíme v kapitole o specifických konstrukcích [specificke-konstrukce-c](../../techniky/specificke-konstrukce-c/ "mention").

## Deklarace a inicializace řetězců

Řetězec deklarujeme jako každou jinou proměnnou. Prázdný řetězec zapisujeme `""` nebo `string.Empty` a odlišuje se od hodnoty `null`, která znamená, že proměnná na žádný řetězec neukazuje. Pro kontrolu obojího slouží metody `string.IsNullOrEmpty` a `string.IsNullOrWhiteSpace`.

```csharp
string a = "Ostrava";
string b = "";                // prázdný řetězec
string? c = null;             // žádný řetězec

Console.WriteLine(string.IsNullOrEmpty(b));        // True
Console.WriteLine(string.IsNullOrWhiteSpace("  "));// True
Console.WriteLine(string.IsNullOrEmpty(c));        // True
```

Metoda `IsNullOrWhiteSpace` navíc považuje za prázdný i text složený jen z mezer, což se hodí při kontrole vstupu od uživatele.

## Literály řetězců

**Literál** je text zapsaný přímo v kódu. Základní podobou jsou dvojité uvozovky: `"text"`. Znak, tedy `char`, zapisujeme do jednoduchých uvozovek: `'a'`. Zvláštní znaky v běžném literálu zapisujeme pomocí escape sekvencí, kterým se věnujeme dále. Více řádků je možné zapsat pomocí _verbatim_ nebo _raw_ literálů.

## Operace s řetězci

### Spojování řetězců

Řetězce spojíme operátorem `+` nebo metodou `string.Concat`, případně sestavíme pomocí interpolace (viz dále). Při spojování většího počtu řetězců v cyklu se vyplatí `StringBuilder`.

```csharp
string name = "Eva";
string surname = "Nováková";
string whole = name + " " + surname;
Console.WriteLine(whole);   // Eva Nováková
```

### Porovnávání řetězců

Operátor `==` a metoda `Equals` porovnávají **obsah** textu a rozlišují velká a malá písmena. Pro porovnání bez ohledu na velikost písmen použijeme `string.Equals` s parametrem `StringComparison.OrdinalIgnoreCase`. Pro řazení slouží `string.Compare` a `CompareTo`.

```csharp
Console.WriteLine("abc" == "abc");                                   // True
Console.WriteLine("abc" == "ABC");                                   // False
Console.WriteLine(string.Equals("abc", "ABC",
    StringComparison.OrdinalIgnoreCase));                            // True
Console.WriteLine("a".CompareTo("b"));                               // záporné číslo, "a" je před "b"
```

Metoda `CompareTo` vrací záporné číslo, nulu nebo kladné číslo podle toho, zda je první text před druhým, stejný, nebo za druhým.

### Zjišťování délky řetězce

Délku řetězce vrací vlastnost `Length`, která počítá znaky v kódování UTF-16. Na rozdíl od polí je to **vlastnost**, nikoli metoda, a proto se píše bez závorek.

### Vyhledávání v řetězcích

Pro hledání slouží metody `Contains` (obsahuje?), `StartsWith` a `EndsWith` (začíná, končí na?) a `IndexOf` (pozice prvního výskytu, případně `-1`, pokud text nenajde), `LastIndexOf` (poslední výskyt).

```csharp
string sentence = "Programování v jazyce C#";
Console.WriteLine(sentence.Contains("jazyce"));     // True
Console.WriteLine(sentence.StartsWith("Prog"));     // True
Console.WriteLine(sentence.IndexOf("v"));           // 12
Console.WriteLine(sentence.IndexOf("Java"));        // -1, nenalezeno
```

### Získávání podřetězců

Metoda `Substring(začátek, délka)` vrátí část textu. Při zadání jediného parametru vrací zbytek řetězce od dané pozice. Alternativou je zápis rozsahu `sentence[0..5]`.

```csharp
string s = "Programování";
Console.WriteLine(s.Substring(0, 7));   // Program
Console.WriteLine(s.Substring(7));      // ování
Console.WriteLine(s[0..7]);             // Program
```

Pokud zadáme pozici mimo řetězec, vyvolá se výjimka `ArgumentOutOfRangeException`.

### Změna velikosti písmen

Metody `ToUpper` a `ToLower` vytvoří text velkými, respektive malými písmeny. Pro porovnávání bez ohledu na velikost je ale spolehlivější `StringComparison.OrdinalIgnoreCase`, protože převod velikosti je závislý na kultuře.

### Odstraňování bílých znaků

Bílé znaky (mezery, tabulátory, zalomení řádků) odstraníme z obou konců metodou `Trim`, z počátku `TrimStart` a z konce `TrimEnd`.

```csharp
string input = "   Ahoj světe  \n";
Console.WriteLine($"[{input.Trim()}]");   // [Ahoj světe]
Console.WriteLine(input.ToUpper());       //    AHOJ SVĚTE
```

### Rozdělování a spojování řetězců

Metoda `Split` rozdělí text podle oddělovače na pole řetězců a statická metoda `string.Join` je naopak spojí dohromady s oddělovačem.

```csharp
string line = "Eva;Jan;Petr";
string[] names = line.Split(';');
Console.WriteLine(names.Length);               // 3
Console.WriteLine(string.Join(", ", names));   // Eva, Jan, Petr
```

Tento postup se používá například při zpracování textových souborů ve formátu CSV.

## Interpolace, raw a verbatim řetězce

**Interpolace řetězců** (`$"..."`) vkládá do textu hodnoty výrazů uvedených ve složených závorkách. Je čitelnější než spojování pomocí `+`.

```csharp
string name = "Eva";
int age = 30;
Console.WriteLine($"{name} má {age} let, za rok {age + 1}.");
```

**Verbatim řetězec** (`@"..."`) bere zpětná lomítka doslova a může zahrnovat více řádků. Hodí se pro cesty k souborům.&#x20;

```csharp
string path = @"C:\Data\soubor.txt";
```

**Raw string literal** (`"""..."""`) umožňuje zapsat libovolný text včetně uvozovek bez escape sekvencí a odsazení se podle uzavírací trojice uvozovek ořízne.

```csharp
string json = """
    {
        "jmeno": "Eva",
        "vek": 30
    }
    """;
Console.WriteLine(json);
```

Raw literál je vhodný pro vkládání JSON, XML nebo SQL. Interpolaci lze kombinovat s oběma zápisy (`$@"..."`, `$"""..."""`).

## Formátování řetězců

Hodnoty lze při výpisu formátovat pomocí **formátovacích řetězců** za dvojtečkou: `{value:formát}`. Za čárkou lze určit šířku pole a zarovnání.

```csharp
double price = 1234.5678;
Console.WriteLine($"{price:F2}");       // 1234,57 (dvě desetinná místa)
Console.WriteLine($"{price:N0}");       // 1 235 (oddělené tisíce)
Console.WriteLine($"{0.256:P1}");      // 25,6 % (procenta)
Console.WriteLine($"[{"Eva",8}]");     // [     Eva] (zarovnání doprava)
Console.WriteLine($"[{"Eva",-8}]");    // [Eva     ] (zarovnání doleva)
```

Výstup závisí na kultuře počítače: v české se používá desetinná čárka, v anglické tečka. Další formátovací řetězce probíráme v rozšiřující části.

Nejčastější formátovací znaky pro čísla shrnuje následující tabulka. Ukázky vycházejí z hodnoty `1234.5678` (kde není uvedeno jinak) a z české kultury.

| Znak | Význam | Příklad zápisu | Výsledek |
| --- | --- | --- | --- |
| `F` | pevný počet desetinných míst | `{price:F2}` | `1234,57` |
| `N` | číslo s oddělenými tisíci | `{price:N2}` | `1 234,57` |
| `C` | měna | `{price:C}` | `1 234,57 Kč` |
| `P` | procenta (hodnota 0,256 = 25,6 %) | `{0.256:P1}` | `25,6 %` |
| `E` | vědecký (exponenciální) zápis | `{price:E2}` | `1,23E+003` |
| `D` | celé číslo doplněné nulami | `{42:D5}` | `00042` |
| `X` | šestnáctkový zápis celého čísla | `{255:X}` | `FF` |

Číslo za znakem určuje počet desetinných míst, u `D` počet číslic. Zástupné znaky se píší za dvojtečku v interpolovaném řetězci nebo ve tvaru `{0:F2}` u `string.Format`.

{% hint style="info" %}
Další formátovací řetězce lze nalézt na [#formatovaci-retezce](string-rozsireni.md#formatovaci-retezce "mention"). Change hint settings\
Pro úplný přehled viz https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings
{% endhint %}

## Escape sekvence

**Escape sekvence** je dvojice znaků začínající zpětným lomítkem, která zastupuje znak, který jinak nelze zapsat. Nejčastější z nich jsou `\n` (nový řádek), `\t` (tabulátor), `\"` (uvozovka), `\\` (zpětné lomítko) a `\u0041` (znak Unicode podle kódu).

```csharp
Console.WriteLine("Řádek 1\nŘádek 2");
Console.WriteLine("Řekl: \"Ahoj\"");
Console.WriteLine("Cesta: C:\\Data");
```

V režimu `@"..."` a v raw literálech escape sekvence nepůsobí.

## Neměnnost typu String, StringBuilder

Řetězec je **neměnný**: žádná operace nemění původní text, ale vždy vytvoří nový řetězec. Metoda `ToUpper` tedy nezmění proměnnou, na které je volána, ale vrátí nový text. Začátečníci někdy zapomenou výsledek uložit.

```csharp
string s = "ahoj";
s.ToUpper();                 // výsledek se zahodí, s zůstává "ahoj"
s = s.ToUpper();             // správně, s je teď "AHOJ"
```

Neměnnost má i důsledek pro výkon. Při opakovaném spojování řetězců v cyklu se pokaždé vytváří nový objekt, což je pomalé a zatěžuje paměť. Pro tyto případy slouží třída **`StringBuilder`**, která uchovává text ve změnitelném bufferu. V takové proměnné pak lze string uvnitř upravovat.

```csharp
using System.Text;

var sb = new StringBuilder();
for (int i = 1; i <= 5; i++)
{
    sb.Append(i).Append(", ");
}
sb.Append("konec");
string result = sb.ToString();
Console.WriteLine(result);   // 1, 2, 3, 4, 5, konec
```

Metoda `Append` přidává text k bufferu a po skončení sestavování získáme výsledný `string` voláním `ToString`. Na rozdíl od spojování pomocí `+` se text při každém kroku nekopíruje.

{% hint style="info" %}
Pro několik málo spojení `StringBuilder` nepotřebujeme. Vyplatí se až při velkém počtu spojení, typicky v cyklu.
{% endhint %}

## Shrnutí

**`string`** je neměnný referenční typ, který uchovává text v UTF-16. Deklarujeme jej literálem v dvojitých uvozovkách, rozlišujeme prázdný řetězec `""` a `null` a testujeme je pomocí `IsNullOrEmpty` a `IsNullOrWhiteSpace`. Základní operace zahrnují spojování (`+`), porovnávání (`==`, `Equals`, `CompareTo`), délku (`Length`), vyhledávání (`Contains`, `StartsWith`, `IndexOf`), podřetězce (`Substring`), změnu velikosti písmen (`ToUpper`, `ToLower`), odstraňování bílých znaků (`Trim`) a dělení a spojování (`Split`, `string.Join`). Moderní zápis nabízí **interpolaci** `$"..."`, **verbatim** `@"..."` a **raw** `"""..."""` řetězce, výstup upravují formátovací řetězce a speciální znaky zapisujeme **escape sekvencemi**. Protože je `string` neměnný, každá úprava vytvoří nový řetězec, a pro časté skládání textu proto používáme `StringBuilder`. Další možnosti porovnání s ohledem na kulturu, formátovací řetězce a lokalizaci najdete v [rozšiřující části](string-rozsireni.md).
