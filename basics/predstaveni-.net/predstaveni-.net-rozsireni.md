# Představení .NET - Extended

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

Tato část navazuje na [základní část](README.md) a není nezbytným minimem pro další práci. Podrobněji si v ní ukážeme, jak .NET zajišťuje spolupráci mezi jazyky (CTS a CLS), jak je členěna knihovna tříd (BCL a FCL), co znamená multiplatformní vývoj a jaký je rozdíl mezi SDK, Runtime a Desktop Runtime.

## Common Type System (CTS)

**Common Type System** (CTS) je souhrn pravidel, která určují, jak se v .NET definují a používají datové typy. Říká například, že existují hodnotové a referenční typy, jak vypadá třída, rozhraní nebo výčet a jaké mohou mít členy. Díky CTS jsou typy společné všem jazykům platformy. Typ `int` v C# je stejný typ jako `Integer` ve Visual Basicu, protože oba odpovídají typu `System.Int32` z CTS. Proto může knihovna napsaná v jednom jazyce předávat objekty programu v jiném, aniž by bylo nutné je převádět. Hodnotovým a referenčním typům se budeme věnovat v kapitole o datových typech.

## Common Language Specification (CLS)

**Common Language Specification** (CLS) je podmnožina pravidel CTS, kterou musí dodržet knihovna, pokud má být použitelná ze všech jazyků .NET. Některé jazyky totiž podporují více možností, než jiné. Například C# rozlišuje velká a malá písmena a může mít dvě členy lišící se jen velikostí písmen, což by ve Visual Basicu, který velikost nerozlišuje, způsobilo problém. Knihovna, která dodržuje CLS, se těmto konstrukcím ve veřejném rozhraní vyhýbá. V běžné aplikační práci se CLS řeší zřídka, má smysl hlavně u knihoven určených pro široké použití.

## Base Class Library (BCL)

**Base Class Library** (BCL) je základní knihovna tříd, která je součástí každého běhového prostředí .NET. Obsahuje typy, které potřebuje téměř každý program: základní datové typy, texty (`string`), kolekce (`List<T>`, `Dictionary<TKey, TValue>`), práci se soubory (`System.IO`), datum a čas, výjimky nebo podporu pro vlákna. Právě třídu `Console`, kterou jsme použili v ukázce, najdeme v BCL. Většinu typů z BCL najdeme ve jmenném prostoru `System` a jeho podřízených jmenných prostorech.

## Framework Class Library (FCL)

**Framework Class Library** (FCL) je širší pojem než BCL. V původním .NET Frameworku zahrnoval BCL a další knihovny pro konkrétní oblasti, jako byly Windows Forms, WPF, ASP.NET nebo přístup k databázím. V moderním .NET se označení FCL používá méně a knihovny se člení spíše na základní část a samostatné balíčky nebo aplikační frameworky. Rozdíl proto stačí chápat takto: BCL je základ potřebný všude, FCL je celek zahrnující i knihovny pro specifické typy aplikací.

{% hint style="info" %}
Správněji je třeba říci, že dnes se hranice mezi BCL a FCL ztrácí, protože mnoho funkcí se distribuuje jako samostatné balíčky NuGet. Oficiální přehled najdete v [dokumentaci .NET](https://learn.microsoft.com/dotnet/).
{% endhint %}

## Cross-platform vývoj

Moderní .NET je **multiplatformní** (*cross-platform*): stejný program lze spustit na Windows, Linuxu i macOS, a to bez nutnosti jej znovu překládat, protože IL je na platformě nezávislý. Vývoj je možné provádět na kterémkoli z těchto systémů. Platí to především pro konzolové aplikace, webové aplikace a služby. Některé technologie jsou ale vázané na konkrétní systém. Například WinForms a WPF fungují pouze na Windows, a pokud potřebujeme grafické rozhraní pro více systémů, použijeme jiné řešení, například .NET MAUI nebo knihovny třetích stran.

Aplikaci lze také publikovat jako **samostatnou** (*self-contained*), kdy je součástí výsledku i běhové prostředí a cílový počítač nemusí mít .NET nainstalovaný. Možnosti publikování ukazuje příkaz `dotnet publish`, kterému se budeme věnovat u práce s příkazovou řádkou.

## .NET SDK, Runtime a Desktop Runtime

Při instalaci .NET se setkáme se třemi pojmy, které je třeba rozlišovat. **.NET SDK** (*Software Development Kit*) obsahuje vše potřebné pro vývoj: kompilátor, nástroje příkazové řádky (`dotnet`) a také běhové prostředí. Instaluje jej vývojář. **.NET Runtime** obsahuje pouze běhové prostředí a základní knihovny, což stačí ke spuštění konzolových aplikací a je určeno pro počítače, na kterých se aplikace pouze spouští. **.NET Desktop Runtime** obsahuje navíc knihovny pro desktopové aplikace WinForms a WPF a existuje pouze pro Windows. Existuje také **ASP.NET Core Runtime** pro webové aplikace.

Nainstalované verze zjistíme v terminálu následujícími příkazy:

```console
dotnet --list-sdks
dotnet --list-runtimes
```

První příkaz vypíše nainstalované verze SDK, druhý nainstalovaná běhová prostředí. Pro vývoj tedy stačí nainstalovat SDK, pro pouhé spuštění hotové aplikace stačí odpovídající Runtime.

## Shrnutí

V rozšiřující části jsme si ukázali, že **CTS** definuje společný systém typů pro všechny jazyky .NET, zatímco **CLS** určuje jejich podmnožinu, která zaručuje použitelnost knihovny ze všech jazyků. **BCL** je základní knihovna tříd dostupná vždy, **FCL** je širší pojem zahrnující i knihovny pro konkrétní typy aplikací. Moderní .NET je **multiplatformní**, takže stejný program lze spustit na Windows, Linuxu i macOS. Pro vývoj instalujeme **.NET SDK**, pro spuštění aplikace stačí **Runtime**, a pro desktopové aplikace na Windows **Desktop Runtime**.
