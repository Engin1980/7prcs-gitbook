# Microsoft Visual Studio/Code - rozšíření

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](./) a není nezbytným minimem. Ukážeme si, jak nám vývojové prostředí pomáhá při psaní kódu (IntelliSense a refaktoring), jak lze totéž, co děláme ve Visual Studiu, provést z příkazové řádky pomocí nástroje `dotnet`, jak vypadá soubor projektu `.csproj` a jak se do projektu přidávají cizí knihovny pomocí NuGetu.

## IntelliSense

**IntelliSense** je souhrn funkcí editoru, které usnadňují psaní kódu. Při psaní nabízí seznam dostupných členů objektu, doplňuje názvy po stisku `Tab` nebo `Enter`, zobrazuje parametry metody a po najetí myší ukazuje dokumentaci. Seznam nabídky vyvoláme ručně zkratkou `Ctrl+Space`. Pokud například za `Console.` zapíšeme začátek `Wr`, editor nabídne `Write` i `WriteLine`. IntelliSense šetří čas, snižuje počet překlepů a pomáhá objevovat možnosti knihoven, aniž bychom museli otevírat dokumentaci. Funguje ve Visual Studiu i ve Visual Studio Code s rozšířením C# Dev Kit.

TODO: obrázek

## Refaktoring a nástroje pro úpravu kódu

**Refaktoring** je úprava struktury kódu beze změny jeho chování, například přejmenování, vyjmutí části kódu do samostatné metody nebo odstranění nepoužívaných řádků. Provádět jej ručně je riskantní, protože snadno zapomeneme některé místo upravit. Prostředí proto nabízí automatické nástroje. Nejužitečnější je **přejmenování** (`F2` nebo `Ctrl+R, R`), které změní název proměnné, metody nebo třídy na všech místech, kde se používá. Dále `Ctrl+.` otevře nabídku rychlých akcí, například `Extract Method` (vyjmutí označeného kódu do metody) nebo doplnění chybějícího `using`. Formátování kódu provedeme zkratkou `Ctrl+K, Ctrl+D`.

{% hint style="info" %}
Zkratky se mohou lišit podle zvoleného schématu kláves a edice prostředí. Všechny příkazy najdeme také v nabídce `Edit > Refactor` nebo v kontextové nabídce kódu.
{% endhint %}

{% hint style="info" %}
Další přehled refaktoringu a rychlých akcí najdeme v dokumentaci [Refactoring in Visual Studio](https://learn.microsoft.com/en-us/visualstudio/ide/refactoring-in-visual-studio).
{% endhint %}

## Práce s .NET CLI

**.NET CLI** (_Command Line Interface_) je nástroj příkazové řádky `dotnet`, který je součástí .NET SDK. Umožňuje provést vše, co děláme v prostředí, bez grafického rozhraní. Je nezbytný při práci ve Visual Studio Code, na serverech a v automatizovaných postupech. Nejčastější příkazy ukazuje následující ukázka:

```powershell
dotnet new console -n PrvniProgram
cd PrvniProgram
dotnet build
dotnet run
```

První příkaz vytvoří nový konzolový projekt ve složce `PrvniProgram`, druhý se do složky přesune, třetí projekt sestaví a poslední jej sestaví (pokud je třeba) a spustí. Seznam dostupných šablon zobrazí `dotnet new list`, nápovědu k libovolnému příkazu `dotnet <příkaz> --help` a nainstalovanou verzi SDK `dotnet --version`. Řešení vytvoříme příkazem `dotnet new sln` a projekt do něj přidáme příkazem `dotnet sln add`. Příkazy jsou na Windows, Linuxu i macOS stejné.

{% hint style="info" %}
Podrobný přehled příkazů najdeme v dokumentaci [.NET CLI overview](https://learn.microsoft.com/en-us/dotnet/core/tools/) a první kroky v návodu [Create a .NET console application using Visual Studio Code](https://learn.microsoft.com/en-us/dotnet/core/tutorials/with-visual-studio-code).
{% endhint %}

## Struktura projektového souboru .csproj

Soubor `.csproj` je textový soubor ve formátu XML, který popisuje projekt: pro jakou verzi .NET se překládá, jaký je typ výstupu a které balíčky používá. Soubory `.cs` se do něj nemusí vypisovat, protože se do projektu zahrnou automaticky ze složky. Typický soubor konzolového projektu vypadá takto:

{% code title="PrvniProgram.csproj" %}
```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```
{% endcode %}

Atribut `Sdk` určuje sadu nástrojů použitou pro sestavení. Vlastnost `OutputType` říká, že výstupem je spustitelný program (`Exe`), u knihovny by byla hodnota `Library`. `TargetFramework` určuje cílovou verzi .NET (`net10.0`). `ImplicitUsings` zapíná automatické přidávání běžných příkazů `using`, a proto v ukázce z prvního projektu nepotřebujeme zapsat `using System;`. `Nullable` zapíná kontrolu odkazů na hodnotu `null`, které se věnuje kapitola o referenčních typech. Soubor lze upravit přímo v textovém editoru nebo ve Visual Studiu dvojklikem na projekt.

## Správa závislostí projektu, NuGet

Většinu knihoven, které potřebujeme nad rámec standardní knihovny .NET, získáváme ze správce balíčků **NuGet**. **Balíček** (_package_) je knihovna zabalená spolu s popisem verze a svých vlastních závislostí. Ve Visual Studiu jej přidáme pravým tlačítkem na projekt a volbou `Manage NuGet Packages`, kde balíček vyhledáme a nainstalujeme. Z příkazové řádky použijeme:

```powershell
dotnet add package Newtonsoft.Json
```

Příkaz stáhne balíček a zapíše odkaz na něj do souboru `.csproj` jako položku `PackageReference` s číslem verze. Při sestavení na jiném počítači se balíčky stáhnou automaticky, příkazem `dotnet restore` je lze stáhnout i ručně. Balíčky lze vyhledávat na stránce [nuget.org](https://www.nuget.org/).

{% hint style="warning" %}
Balíčky jsou kód třetích stran. Před použitím proto kontrolujeme jejich popularitu, autora a aktuálnost, protože nevhodný balíček může být zdrojem chyb nebo bezpečnostních rizik.
{% endhint %}

## Shrnutí

**IntelliSense** nabízí doplňování kódu, nápovědu k parametrům a dokumentaci při psaní. **Refaktoring** pomáhá bezpečně přejmenovat a přeskupit kód, například pomocí `F2` a `Ctrl+.`. **.NET CLI** s příkazem `dotnet` umožňuje vytvářet, sestavovat a spouštět projekty (`dotnet new`, `dotnet build`, `dotnet run`) bez grafického prostředí. Soubor **`.csproj`** v XML popisuje typ výstupu, cílovou verzi (`TargetFramework`) a závislosti projektu. Cizí knihovny získáváme jako balíčky z **NuGetu**, a to ve Visual Studiu nebo příkazem `dotnet add package`.
