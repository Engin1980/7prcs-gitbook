# 1. Představení .NET

**Základní pojmy**
- Historie a vývoj platformy .NET
- Co je .NET a k čemu slouží
- Rozdíl mezi .NET Framework, .NET Core a moderním .NET, Verze .NET a jejich kompatibilita
- Architektura platformy .NET
- Common Language Runtime (CLR)
- Common Intermediate Language (CIL / IL)
- Just-In-Time kompilace (JIT)
- Garbage Collector (GC)
- Základní komponenty platformy .NET
- Programovací jazyky podporované platformou .NET
- C# jako hlavní programovací jazyk platformy
- Vývojové možnosti platformy .NET

**Rozšiřující pojmy**
- Common Type System (CTS)
- Common Language Specification (CLS)
- Base Class Library (BCL)
- Framework Class Library (FCL)
- Cross-platform vývoj
- .NET SDK, Runtime a Desktop Runtime

# 2. Microsoft Visual Studio

**Základní pojmy**
- Představení vývojového prostředí Microsoft Visual Studio
- Edice Visual Studia
- Visual Studio vs. Visual Studio Code
- Instalace a konfigurace Visual Studia - **nedělat, už je hotovo v jiné kapitole a bude začleněno; nechat jen nadpis kapitoly a TODO poznámku**
- Instalace Visual Studio Code
- Pracovní prostředí a jeho základní části
- Řešení (Solution) a projekty (Project)
- Práce s průzkumníkem řešení (Solution Explorer)
- Vytvoření projektu a výběr šablony
- Sestavení (Build) a spuštění aplikace
- Chyby při kompilaci a jejich řešení

**Rozšiřující pojmy**
- IntelliSense
- Refaktoring a nástroje pro úpravu kódu
- Práce s .NET CLI
- Struktura projektového souboru .csproj
- Správa závislostí projektu, NuGet

# 3. Jazyk C# a základní programové konstrukce

**Základní pojmy**
- Historie a vývoj jazyka C#
- Vlastnosti a charakteristika jazyka C#
- Základní syntaxe jazyka C#
- Struktura programu v C#
- Metoda Main a vstupní bod aplikace
- Top-level statements
- Identifikátory a klíčová slova
- Proměnné a konstanty, rozsah platnosti proměnných
- Základní operátory – aritmetické, relační a logické
- Podmíněné příkazy (if, else, switch, switch expressions - jen jako příklad, bez vysvětlování pattern matching, ternární operátor)
- Cykly (for, while, do-while, foreach)
- Příkazy break a continue
- Základní vstup a výstup (Console.ReadLine, Console.WriteLine)
- Komentáře v C#
- XML dokumentační komentáře
- Pravidla pojmenování identifikátorů a konvence C#

**Rozšiřující pojmy**
(nejsou)

# 4. Datové typy v C#

Poznámka: Cílem je nevysvětlovat, co je OOP (to znají studenti z jiných kurzů), ale jak se dělá v C#. Je tedy nežádoucí vysvětlovat podrobně základní pojmy, stačí jen naznačit. Studenti mají znalost z předmětu Java.

**Základní pojmy**
- Datové typy v C#
- Rozdělení datových typů na hodnotové a referenční, rozdíl mezi nimi
- Deklarace a inicializace proměnných
- Základní datové typy
-- Číselné datové typy
--- Základní celočíselné datové typy (byte, short, int, long)
--- Datové typy s desetinnou čárkou (float, double, decimal)
-- Datový typ bool
-- Datový typ char
-- Datový typ enum
-- Rozsah a přesnost datových typů
-- Implicitní a explicitní konverze datových typů
- Členové datových typů (+ velmi stručný úvod do zapouzdřední v OOP)
-- pole
-- vlastnosti, getter a setter
-- metody
-- konstruktor
-- funkce ToString() (zatím jen úvodní vysvětlení)
-- Modifikátory přístupu (public, private, protected, internal)
-- Konstruktor a jeho význam
-- Konstantní a readonly členy
- Statické a instanční členy
-- Statické metody, vlastnosti a pole
-- Statické třídy a statický konstruktor


**Rozšiřující pojmy**
- Konverze pomocí Convert a Parse
- TryParse a bezpečná konverze
- Checked a unchecked konverze
- Immutable datové typy
- Bitové operátory
- Výčtové typy s příznaky (Flags)
- Životní cyklus objektu, správa paměti a Garbage Collector (jen odkázat na text dříve)
- Value equality a reference equality

# 5. Hodnotové datové typy, struct

**Základní pojmy**
- Hodnotové datové typy
- Princip ukládání hodnotových typů
- Nullable hodnotové typy (int?, bool?)
- Struktury (struct)
- Deklarace a vytváření struktur
- Členové struktur
- Konstruktor struktur

**Rozšiřující pojmy**
- readonly struct
- ref struct
- Value equality u struktur a záznamů
- Kopírování hodnotových typů
- Boxing hodnotových typů

# 6. Referenční datové typy

**Základní pojmy**
- Referenční datové typy
- Nullable Reference Types
- Třída (class)
- Objekt a instance třídy
- Vytvoření instance pomocí operátoru new
- Reference a práce s referencemi
- Null reference

**Rozšiřující pojmy**
- Automatické vlastnosti
- Init-only vlastnosti
- Vnořené třídy
- NullReferenceException
- Kompozice objektů

# 7. Records

**Základní pojmy**
- Záznamy (record)
- Deklarace a vytváření záznamů
- Rozdíl mezi struct a record
- Rozdíl mezi struct a class
- record struct a record class
- Positional records
- with expressions

# 8. Datový typ String

**Základní pojmy**
- Charakteristika datového typu String
- Deklarace a inicializace řetězců
- Literály řetězců
- Operace s řetězci
-- Spojování řetězců
-- Porovnávání řetězců
-- Zjišťování délky řetězce
-- Vyhledávání v řetězcích
-- Získávání podřetězců
-- Změna velikosti písmen
-- Odstraňování bílých znaků
-- Rozdělování a spojování řetězců
- Interpolace řetězců, Raw string literals, verbatim string literals
- Formátování řetězců
- Escape sekvence
- Neměnnost (immutability) typu String, StringBuilder

**Rozšiřující pojmy**
- StringComparison
- Porovnávání řetězců s ohledem na kulturu
- Formátovací řetězce
- Verbatim string literals
- Raw string literals
- CultureInfo a lokalizace textu

# 9. Datový typ DateTime a práce s datem a časem

**Základní pojmy**
- Datový typ DateTime
- Vytváření a inicializace hodnot DateTime
- Získávání aktuálního data a času
- Základní operace s datem a časem
- Porovnávání hodnot data a času
- Přičítání a odečítání časových intervalů
- Datový typ TimeSpan
- Formátování data a času
- Parsování textu na datum a čas
- Formátovací řetězce pro datum a čas
- CultureInfo a lokalizace data a času

**Rozšiřující pojmy**
- DateTimeKind
- DateTimeOffset
- UTC a lokální čas
- Časová pásma
- Časové posuny a letní čas
- TryParse a TryParseExact
- Přesnost a omezení reprezentace času

# 10. Dědičnost

Poznámka: Cílem je nevysvětlovat, co je dědičnost (to znají studenti z jiných kurzů), ale jak se dělá v C#. Je tedy nežádoucí vysvětlovat podrobně základní pojmy, stačí jen naznačit.

**Základní pojmy**
- Objektově orientované programování (OOP)
- Deklarace dědičnosti
- Klíčové slovo base
- Klíčové slovo protected
- Konstruktor v dědičnosti
- Volání konstruktoru předka
- Virtuální metody (virtual)
- Přepisování metod (override)
- Abstraktní třídy (abstract)
- Abstraktní metody

**Rozšiřující pojmy**
- Řetězení konstruktorů
- Skrytí členů pomocí new
- Zapečetěné metody a třídy (sealed)
- Přístup k členům základní třídy
- Víceúrovňová dědičnost
- Kompozice versus dědičnost

# 11. Rozhraní (Interfaces)

**Základní pojmy**
- Princip rozhraní
- Deklarace rozhraní
- Implementace rozhraní
- Použití rozhraní
- Vícenásobná implementace rozhraní
- Rozdíl mezi rozhraním a abstraktní třídou
- Polymorfní využití rozhraní

**Rozšiřující pojmy**
- Explicitní implementace rozhraní
- Výchozí implementace metod v rozhraní
- Dědičnost rozhraní
- Rozhraní jako kontrakt

# 12. Polymorfismus

**Základní pojmy**
- Princip polymorfismu
- Polymorfismus prostřednictvím dědičnosti
- Polymorfismus prostřednictvím rozhraní
- Přetěžování metod (overloading)
- Přepisování metod (overriding)
- Rozdíl mezi overloading a overriding
- Virtuální volání metod
- Pozdní vazba (late binding)
- Typová kontrola pomocí is
- Přetypování pomocí as a explicitní konverze

**Rozšiřující pojmy**
- Polymorfismus v kolekcích
- Návrhové vzory využívající polymorfismus
- Princip substituce (Liskov Substitution Principle)
- Polymorfismus a návrh aplikací

# 13. Výjimky

Poznámka: Cílem zde není vysvětlit, co jsou výjimky. Studenti to znají z kurzů Java. Cílem je jen ukázat, jak se to realizuje v C# a případné odlišnosti od jiných běžných jazyků.

**Základní pojmy**
- Výjimky (exceptions)
- Princip zpracování výjimek
- Základní typy výjimek
- Hierarchie výjimek
- Bloky try, catch a finally
- Vyvolání výjimky pomocí throw
- Zpracování výjimek
- Vytvoření vlastní výjimky
- Výjimky při běhu aplikace
- Rozdíl mezi chybou kompilace a výjimkou za běhu

**Rozšiřující pojmy**
- Vnořené bloky try-catch
- Filtrování výjimek (when)
- Vnitřní výjimka (InnerException)
- Zachování zásobníku volání při opětovném vyhození výjimky
- Výjimky versus návratové chybové hodnoty
- Best practices při zpracování výjimek
- Výjimky v asynchronních metodách
- Výjimky při práci se soubory

# 14. Specifické konstrukce a pokročilé jazykové prvky C#

**Základní pojmy**
- Tuple
-- Tuple a ValueTuple – uspořádané skupiny hodnot
-- Pojmenované a nepojmenované tuples
-- Deconstruction – rozklad tuple a objektů do samostatných proměnných
- Null Handling
-- Operátor null-coalescing (??)
-- Operátor null-coalescing assignment (??=)
-- Null-conditional operátor (?. a ?[])
-- Operátor null-forgiving (!)
- Operátor nameof
- Operátor typeof a GetType()
- Přetěžování operátorů, operátory implicitního a explicitního typování
- Klíčové slovo var a implicitní typování
- Extension Methods – rozšiřující metody
- In, out a ref parametry, Params collections
- Object a collection initializers – inicializátory objektů a kolekcí
- Indexery (indexers)
- Index a Range operátory (^ a ..)
- Pattern matching – porovnávání podle vzorů
- is a switch expressions
- is not operátor
- Generické typy a metody (stručné vysvětlení)
-- Omezení generických typů (where)
-- Variance generických typů (in, out)

**Rozšiřující pojmy**
- Lokální funkce (Local Functions)
- Lambda výrazy a anonymní funkce
- Expression-bodied members – členy s výrazovým tělem (=>)
- Auto-implemented properties – automaticky implementované vlastnosti
- Required a init-only členy
- Property patterns - poorovnávání podle vlastností objektu
- Primary constructors
- File-scoped namespaces
- Global using directives
- Using declarations – deklarace using bez bloku
- Alias directives – aliasy jmenných prostorů a typů
- Partial classes, partial methods a partial properties
- Ref returns a ref locals
- Klíčové slovo dynamic
- Discard operator (_) – ignorování nepotřebných hodnot
- Target-typed new expressions
- Default literals a default expressions
- Record types a with expressions
- Checked a unchecked výrazy
- Caller Information Attributes

# 14+ Lambda výrazy

**Základní pojmy**

- Syntaxe lambda výrazů (=>), zápis parametrů a těla výrazu.
- Jednoduché a vícepříkazové lambda výrazy.
- Lambda výrazy bez parametrů, s jedním nebo více parametry.
- Návratové hodnoty a odvození typů.
- Předávání lambda výrazů jako parametrů metod.
- Rozdíl mezi lambda výrazy a pojmenovanými metodami.
- Zachytávání proměnných z okolního kontextu (closures).
- Základní typy lambda výrazů - predikát (x=>bool), selector (x=>y), Func, Action.

**Rozšiřující pojmy**
- Rozdíl mezi expression lambdas a statement lambdas.
- Typované a implicitně typované parametry.
- Zachytávání lokálních proměnných, jejich životnost a případná úskalí.

# 15. Kolekce, základní operace, rozšiřující metody a LINQ

**Základní pojmy**
- Kolekce v C#
- Pole (Array)
- Jednorozměrná a vícerozměrná pole
- Dynamická kolekce List<T>
- Kolekce HashSet<T>
- Kolekce Queue<T> a Stack<T>
- Kolekce Dictionary<TKey, TValue>
- Generické a negenerické kolekce
- Základní operace s kolekcemi
-- Přidávání, odebírání a vyhledávání prvků
-- Procházení kolekcí pomocí foreach
-- Rozhraní IEnumerable<T> a ICollection<T>
- Úvod do LINQ
-- Syntaxe LINQ – query syntax a method syntax
-- Základní operace LINQ (Where, Select, OrderBy)
-- Agregační operace (Count, Sum, Min, Max, Average)
-- Výběr prvků (First, FirstOrDefault, Single, SingleOrDefault)
-- Práce s kolekcemi pomocí LINQ

**Rozšiřující pojmy**
- Inicializace kolekcí (collection expressions), rozšiřování kolekcí pomocí ..
- Rozhraní IEnumerable<T>, IQueryable<T> a jejich rozdíly
- Deferred execution (odložené vyhodnocení)
- Okamžité vyhodnocení LINQ dotazů (ToList, ToArray)
- GroupBy a Join
- Any, All a Contains
- SelectMany
- Distinct a DistinctBy
- ThenBy a vícenásobné řazení
- Anonymní typy
- Výkonnostní aspekty LINQ

# 16. Delegáti a události

**Základní pojmy**
- Delegát (delegate)
- Deklarace delegáta
- Vytvoření instance delegáta
- Volání delegáta
- Předávání metod jako parametrů
- Multicast delegáti
- Vestavěné delegáty Action a Func
- Predikát Predicate<T>
- Události (events)
- Deklarace události
- Vyvolání události
- Přihlášení a odhlášení odběratele události
- EventHandler a EventHandler<TEventArgs>
- Vztah mezi delegátem a událostí

**Rozšiřující pojmy**
- Anonymní metody
- Zachycení proměnných (closures)
- Vlastní delegáti versus Action a Func
- Vlastní typy argumentů událostí
- Bezpečné vyvolávání událostí
- Odhlášení odběratelů a správa životního cyklu
- Slabé události (Weak Events)

# 17. Asynchronní programování, async/await

**Základní pojmy**
- Synchronní a asynchronní programování
- Blokující a neblokující operace
- Princip asynchronního programování v .NET
- Klíčová slova async a await
- Návratové typy Task a Task<T>
- Spuštění asynchronní metody
- Čekání na dokončení asynchronní operace
- Task.WhenAll a Task.WhenAny
- CancellationToken a rušení operací
- Zpracování výjimek v asynchronních metodách
- Asynchronní metody v .NET knihovnách
- Best practices při návrhu asynchronních metod

**Rozšiřující pojmy**
- Task-based Asynchronous Pattern (TAP)
- Task.Run a jeho vhodné použití
- SynchronizationContext
- IAsyncEnumerable<T> a await foreach
- ValueTask a ValueTask<T>
- Rizika paralelního vykonávání v asynchronních přístupech (jen vysvětlit): Race conditions, Deadlock
- Async streams
- Yield return a yield break – iterátory
- Async iterators a await foreach

# 19. Jmenný prostor System.IO a práce se soubory

**Základní pojmy**
- Jmenné prostory (namespace)
- Jmenný prostor System.IO
- Práce se souborovým systémem
-- Třída File
-- Třída Directory
-- Třída Path
-- Třída FileInfo a DirectoryInfo
-- Vytváření a mazání souborů a adresářů
-- Kopírování a přesouvání souborů
-- Čtení a zápis textových souborů
- Práce se soubory
--Třídy Stream a FileStream
-- Třídy StreamReader a StreamWriter
-- Otevírání a zavírání souborů
-- Správné uvolňování prostředků pomocí using
-- Zpracování výjimek při práci se soubory

**Rozšiřující pojmy**
- Abstraktní třída Stream a její odvozené typy
- MemoryStream
- BufferedStream
- BinaryReader a BinaryWriter
- Čtení a zápis binárních dat
- Asynchronní operace se soubory
- File.ReadAllTextAsync a File.WriteAllTextAsync
- FileSystemWatcher
- Práce s cestami a relativními a absolutními adresami
- Práce s metadaty souborů
- Kódování znaků (Encoding, UTF-8)
- Serializace a deserializace JSON
- System.Text.Json
- Bezpečnost při práci se soubory
- Přístupová práva a oprávnění
- Zpracování velkých souborů a streamování dat
- IDisposable a IAsyncDisposable
