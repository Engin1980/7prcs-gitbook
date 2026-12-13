# Microsoft Visual Studio/Code

Programovat lze i v obyčejném textovém editoru a program přeložit v příkazové řádce, ale pro větší projekty je to pracné. Proto programátoři používají **vývojová prostředí** (_IDE_, _Integrated Development Environment_), která spojují editor kódu, kompilátor, ladění a správu projektu v jedné aplikaci. Pro platformu .NET se nejčastěji používají dva nástroje od společnosti Microsoft: plnohodnotné **Visual Studio** a lehčí **Visual Studio Code**. V této kapitole si oba nástroje představíme, porovnáme je a vysvětlíme, kdy který zvolit. Ukážeme si instalaci Visual Studio Code a seznámíme se s pracovním prostředím, s pojmy řešení a projekt a s průzkumníkem řešení. Vytvoříme první projekt, sestavíme jej a spustíme a nakonec si ukážeme, jak číst a opravovat chyby při kompilaci.

## Představení vývojového prostředí Microsoft Visual Studio

**Microsoft Visual Studio** (zkráceně MSVS nebo VS) je rozsáhlé vývojové prostředí pro Windows. Obsahuje editor s nápovědou při psaní kódu, kompilátor, **ladicí program** (_debugger_), návrháře grafických rozhraní, správu verzí, nástroje pro testování a mnoho dalšího. Je primárním nástrojem pro desktopové aplikace WinForms a WPF a poskytuje nejpohodlnější práci s velkými řešeními o více projektech. Cenou za množství funkcí je velikost instalace a vyšší nároky na počítač.

## Edice Visual Studia

Visual Studio existuje ve třech edicích. **Community** je zdarma pro studenty, jednotlivce a malé týmy a pro naši výuku plně dostačuje. **Professional** je určena pro samostatné vývojáře a malé týmy a **Enterprise** pro větší organizace; obě jsou placené a obsahují navíc pokročilé nástroje pro testování, analýzu kódu a týmovou spolupráci. Pro všechny úlohy v tomto kurzu stačí edice Community. Aktuální podmínky licencování najdete na [stránkách Visual Studia](https://visualstudio.microsoft.com/cs/).

## Visual Studio vs. Visual Studio Code

Názvy jsou si podobné, ale jde o dva zcela odlišné produkty. **Visual Studio Code** (VS Code) je lehký, rychlý editor kódu, který běží na Windows, Linuxu i macOS. Sám o sobě podporuje jen základní úpravy textu, ostatní funkce se do něj přidávají pomocí **rozšíření** (_extensions_). Pro práci s C# se používá rozšíření C# Dev Kit. Visual Studio je naopak kompletní prostředí, které potřebné funkce obsahuje hned po instalaci.

Pro výuku v tomto kurzu doporučujeme Visual Studio, protože je pro začátečníky pohodlnější a obsahuje návrháře potřebné pro WinForms a WPF. VS Code je vhodná volba, pokud pracujeme na Linuxu nebo macOS, potřebujeme menší nástroj, nebo upravujeme kód jen občas. Srovnání shrnuje následující tabulka.

| Vlastnost               | Visual Studio             | Visual Studio Code        |
| ----------------------- | ------------------------- | ------------------------- |
| Typ                     | Plnohodnotné IDE          | Editor kódu s rozšířeními |
| Platformy               | Windows                   | Windows, Linux, macOS     |
| Velikost a rychlost     | Rozsáhlé, pomalejší start | Lehké, rychlé             |
| Návrháře WinForms a WPF | Ano                       | Ne                        |
| Cena                    | Community zdarma          | Zdarma                    |

## Instalace a konfigurace Visual Studia

TODO: Instalaci a konfiguraci Visual Studia popisuje samostatná stránka [Instalace MS Visual Studio](../instalace-ms-visual-studio.md). Obsah této stránky bude do kapitoly začleněn; do té doby zde ponecháváme pouze nadpis.

## Instalace Visual Studio Code

Instalace Visual Studio Code je jednoduchá. Instalátor stáhneme ze stránky [code.visualstudio.com](https://code.visualstudio.com/) a spustíme. Na Windows lze použít také správce balíčků `winget`. Pro programování v C# je dále nutné nainstalovat .NET SDK (viz předchozí kapitola) a v panelu rozšíření vyhledat a nainstalovat **C# Dev Kit**.

{% tabs %}
{% tab title="Windows" %}
```powershell
winget install Microsoft.VisualStudioCode
```
{% endtab %}

{% tab title="macOS" %}
```console
brew install --cask visual-studio-code
```
{% endtab %}

{% tab title="Linux" %}
Na Linuxu použijeme balíček pro naši distribuci ze stránky [code.visualstudio.com](https://code.visualstudio.com/) nebo správce balíčků distribuce. Postup se liší podle distribuce, proto jej zde neuvádíme.
{% endtab %}
{% endtabs %}

Instalaci ověříme po restartu terminálu příkazem `code --version`.

Samotné VS Code je jen univerzální editor kódu a pro vývoj v C# a .NET jej musíme doplnit **rozšířeními** (*extensions*). Základem je rozšíření **C# Dev Kit** od Microsoftu, které přidává průzkumník řešení, spouštění a ladění, práci s testy a chytré doplňování kódu. Nainstaluje s sebou i rozšíření **C#**, které poskytuje jazykovou podporu. Rozšíření najdeme v postranním panelu `Extensions` (`Ctrl+Shift+X`), kde je vyhledáme podle názvu a tlačítkem `Install` nainstalujeme. Podrobnosti jsou na stránkách rozšíření [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) a [C#](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csharp).

{% hint style="info" %}
Postup od instalace po první spuštěný program ve VS Code najdete v oficiálním návodu [Getting started with C# in VS Code](https://code.visualstudio.com/docs/csharp/get-started).
{% endhint %}

## Pracovní prostředí a jeho základní části

Po spuštění Visual Studia a otevření projektu uvidíme okno rozdělené na několik částí. Uprostřed je **editor kódu**, ve kterém píšeme program. Na pravé straně je **průzkumník řešení** (_Solution Explorer_), který zobrazuje soubory projektu. Dole se nachází okno **Seznam chyb** (_Error List_), které vypisuje chyby a varování, a okno **Výstup** (_Output_), do kterého se zapisuje průběh sestavení. V horní části je nabídka a panel nástrojů s tlačítkem pro spuštění aplikace. Okna lze přesouvat, skrývat a obnovit pomocí nabídky `View`.

TODO: obrázek – Prompt: "Screenshot of Microsoft Visual Studio main window with an open C# console project, dark theme, with red rectangles and Czech labels 'Editor kódu' for the central editor, 'Průzkumník řešení' for the right panel, 'Seznam chyb' for the bottom panel and 'Tlačítko Spustit' for the green start button in the toolbar."

Visual Studio Code vypadá podobně, ale je jednodušší. Vlevo je svislý panel s ikonami (soubory, hledání, správa verzí, ladění, rozšíření), vedle něj průzkumník souborů a uprostřed editor. Protože nepracuje s pojmem řešení tak výrazně, otevíráme v něm obvykle celou složku (`File > Open Folder`).

## Řešení (Solution) a projekty (Project)

Ve Visual Studiu se kód organizuje do dvou úrovní. **Projekt** (_project_) je jeden celek, který se přeloží do jednoho výstupu, například programu `.exe` nebo knihovny `.dll`. Obsahuje zdrojové soubory a soubor s nastavením, tzv. `.csproj`. **Řešení** (_solution_) je kontejner, který sdružuje jeden nebo více projektů, které k sobě patří. Například řešení webové aplikace může obsahovat projekt s webem, projekt s knihovnou obchodní logiky a projekt s testy. Řešení má vlastní soubor s příponou `.sln` (novější verze nástrojů používají také `.slnx`), který určuje, které projekty do něj patří.

```mermaid
flowchart TB
    S["Řešení (.sln)"] --> P1["Projekt Web (.csproj)"]
    S --> P2["Projekt Logika (.csproj)"]
    S --> P3["Projekt Testy (.csproj)"]
    P1 --> F1["Soubory .cs"]
    P2 --> F2["Soubory .cs"]
    P3 --> F3["Soubory .cs"]
```

Pro první programy bude naše řešení obsahovat vždy jediný projekt. Vícero projektů budeme používat až později, například v praktických úlohách.

{% hint style="info" %}
Přípona `.csproj` označuje projekt v jazyce C#. Projekty v jiných jazycích mají příponu podle svého hlavního jazyka, například `.fsproj` pro F# nebo `.vbproj` pro Visual Basic. Řešení (`.sln`) může obsahovat i projekty různých jazyků najednou.
{% endhint %}

## Práce s průzkumníkem řešení (Solution Explorer)

**Průzkumník řešení** (_Solution Explorer_) je panel, který zobrazuje strukturu řešení jako strom: na vrcholu řešení, pod ním projekty a v nich jednotlivé soubory a složky. Dvojklikem na soubor jej otevřeme v editoru. Pravým tlačítkem na projekt nebo složku zobrazíme nabídku, ze které můžeme přidat nový soubor (`Add > New Item`), novou třídu (`Add > Class`) nebo složku, soubor přejmenovat či smazat. Přejmenování souboru nabídne i přejmenování třídy, kterou obsahuje, což doporučujeme potvrdit. Pokud panel omylem zavřeme, otevřeme jej přes `View > Solution Explorer`.

Důležitá je položka **Dependencies** (závislosti), která ukazuje knihovny a balíčky, které projekt používá. Správě závislostí se věnuje rozšiřující část.

## Vytvoření projektu a výběr šablony

Nový projekt vytvoříme ve Visual Studiu volbou `File > New > Project`, případně tlačítkem `Create a new project` na úvodní obrazovce. Zobrazí se seznam **šablon** (_templates_), tedy předpřipravených koster projektů pro různé typy aplikací. Pro naše první programy zvolíme šablonu **Console App** pro jazyk C#. Pozor, existují i šablony se stejným názvem pro .NET Framework; my vybíráme tu, která je označena jako moderní .NET. Dále zadáme název projektu a umístění na disku a v posledním kroku zvolíme verzi .NET.

{% hint style="info" %}
Pro název projektu a řešení používáme názvy bez mezer a diakritiky, například `FirstProgram`. Název se totiž používá pro jmenný prostor, složku i výsledný soubor.
{% endhint %}

TODO: obrázek – Prompt: "Screenshot of the Visual Studio 'Create a new project' dialog with the C# language filter, the 'Console App' template highlighted by a red rectangle, clean realistic style, dark theme, Czech label 'Zvolte šablonu Console App'."

Ve Visual Studio Code stejnou věc provedeme v terminálu příkazem `dotnet new console`, kterému se věnujeme v rozšiřující části.

Vygenerovaná šablona obsahuje soubor `Program.cs` s jedním příkazem:

```csharp
Console.WriteLine("Hello, World!");
```

Program vypíše text do konzole a skončí. Tuto zjednodušenou formu zápisu si vysvětlíme v kapitole o jazyce C#.

## Sestavení (Build) a spuštění aplikace

Zdrojový kód musí být před spuštěním přeložen. Tomuto procesu, který zahrnuje překlad kódu kompilátorem a vytvoření výsledných souborů, říkáme **sestavení** (_build_). Provedeme jej příkazem `Build > Build Solution` nebo zkratkou `Ctrl+Shift+B`. Výsledek je uložen ve složce `bin` v adresáři projektu a o průběhu se dozvíme z okna Výstup.

Aplikaci spustíme zelenou šipkou v panelu nástrojů. Visual Studio nabízí dva způsoby spuštění. Klávesa `F5` spustí program s připojeným **ladicím programem**, který umožňuje program zastavit v zadaném místě a prohlížet hodnoty proměnných. Zkratka `Ctrl+F5` spustí program bez ladění, což je rychlejší. Před spuštěním se projekt vždy automaticky sestaví, pokud došlo ke změně. Konzolové okno se po skončení programu při spuštění pomocí `F5` může hned zavřít. V takovém případě použijeme `Ctrl+F5`, které okno ponechá otevřené.

{% hint style="info" %}
Ve Visual Studio Code program spustíme příkazem `dotnet run` v terminálu ve složce projektu, případně tlačítkem `Run` nad metodou `Main`, pokud ji rozšíření nabízí.
{% endhint %}

Celý postup práce shrnuje následující schéma.

```mermaid
flowchart LR
    A["Úprava kódu"] --> B["Sestavení (Build)"] --> C{"Bez chyb?"}
    C -->|"ano"| D["Spuštění"] --> E["Kontrola výsledku"] --> A
    C -->|"ne"| F["Oprava chyb"] --> A
```

## Chyby při kompilaci a jejich řešení

Pokud kód porušuje pravidla jazyka, kompilátor jej odmítne přeložit a vypíše **chybu kompilace** (_compile error_). Taková chyba se projeví v okně Seznam chyb a nesprávný kód je v editoru podtržen červenou vlnovkou. Každá chyba má **kód** (například `CS0103`), popis, soubor a číslo řádku. Dvojklikem na chybu se přesuneme na příslušné místo. Zkusme si to na následujícím programu, ve kterém jsme se překlepli v názvu metody:

```csharp
Console.WritLine("Ahoj");
```

Kompilátor ohlásí chybu, že typ `Console` neobsahuje definici pro `WritLine`. Podtržený je právě překlep. Po opravě na `WriteLine` chyba zmizí. Při opravě chyb se řídíme několika zásadami. Čteme chybovou zprávu pozorně, protože obvykle přímo říká, co je špatně. Opravujeme chyby od první, protože jedna chyba často způsobí řadu dalších, které po její opravě zmizí. A nezapomínáme, že místo, kde kompilátor chybu ohlásí, může být až důsledkem chyby o řádek dříve, například chybějícího středníku.

{% hint style="warning" %}
Chyba kompilace je něco jiného než chyba za běhu. Program s chybou kompilace se vůbec nespustí. Chyby za běhu, tedy výjimky, nastanou až při spuštěném programu a budeme se jim věnovat v samostatné kapitole.
{% endhint %}

Visual Studio navíc u mnoha chyb nabízí **rychlé opravy**: po najetí na podtržený kód se objeví žárovka (nebo klávesová zkratka `Ctrl+.`), která navrhne řešení, například doplnění chybějícího příkazu `using`.

## Shrnutí

Visual Studio je plnohodnotné vývojové prostředí pro Windows, zatímco Visual Studio Code je lehký editor rozšiřitelný o podporu C# a dostupný na všech platformách. Visual Studio existuje v edicích Community, Professional a Enterprise, přičemž pro výuku stačí edice Community. Pracovní prostředí tvoří editor kódu, průzkumník řešení, Seznam chyb a okno Výstup. Kód se organizuje do projektů (`.csproj`), které sdružuje řešení (`.sln`). Nový projekt vytvoříme výběrem šablony, pro začátek šablony Console App. Aplikaci sestavíme pomocí `Ctrl+Shift+B` a spustíme klávesou `F5` nebo `Ctrl+F5`. Chyby kompilace se zobrazují v okně Seznam chyb a opravujeme je od první. Další možnosti, například IntelliSense, refaktoring, nástroj `dotnet`, strukturu souboru `.csproj` a správu závislostí pomocí NuGetu, najdete v [rozšiřující části](microsoft-visual-studio-code-rozsireni.md).
