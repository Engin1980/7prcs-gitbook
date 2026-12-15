# Intro

Vítejte ve studijní opoře věnované programovacímu jazyku **C#** a platformě **.NET**. Kurz je určen studentům, kteří už mají zkušenost s objektově orientovaným programováním z jiného jazyka (typicky z Javy), a proto nevysvětluje, co je třída, dědičnost nebo výjimka, ale ukazuje, jak se tyto věci dělají v C# a v čem se liší od jazyků, které už znáte. Text je členěn do několika částí: nejprve se seznámíme s platformou a vývojovým prostředím, poté projdeme datové typy, objektové prostředky jazyka a pokročilejší techniky a nakonec se podíváme na praktické aplikace.

Kurz slouží jako základní studijní zdroj pro předmět KIP/7PRCS.

## Co kurz obsahuje

V části **Basics** si představíme platformu .NET, její architekturu (běhové prostředí CLR, mezijazyk IL, kompilaci JIT a správu paměti pomocí Garbage Collectoru) a vývojová prostředí Microsoft Visual Studio a Visual Studio Code. Ukážeme si, jak vytvořit, sestavit a spustit první projekt, a projdeme základní syntaxi jazyka C#: strukturu programu, proměnné, operátory, podmínky, cykly, vstup a výstup a konvence pojmenování.

Část **Datové typy** se věnuje tomu, jak C# pracuje s daty. Vysvětlíme rozdíl mezi hodnotovými a referenčními typy, základní číselné typy, `bool`, `char` a výčty, členy typů (pole, vlastnosti, metody, konstruktory) a statické členy. Navážeme strukturami (`struct`), třídami (`class`) a záznamy (`record`), následuje práce s textem (`string`), s datem a časem (`DateTime`, `TimeSpan`), s kolekcemi (`List<T>`, `Dictionary<TKey, TValue>` a další) včetně úvodu do dotazovacího jazyka LINQ a práce se soubory v jmenném prostoru `System.IO`.

Část **Dědičnost** pokrývá základní prostředky objektově orientovaného návrhu v C#: dědičnost (`base`, `protected`, `virtual`, `override`, `abstract`), rozhraní (`interface`) a polymorfismus včetně typových kontrol pomocí `is` a `as`.

V části **Techniky** se podíváme na mechanismy, které jsou pro C# typické: zpracování výjimek, lambda výrazy, delegáty a události, specifické jazykové konstrukce (n-tice, práce s `null`, rozšiřující metody, pattern matching, generika a další) a asynchronní programování pomocí `async` a `await`.

Poslední část **practical** je zaměřena na praktické aplikace; ukazuje, jak se dosud probraná látka uplatní v konzolových aplikacích a v aplikacích s grafickým rozhraním. Tyto části budou probírány na cvičeních kurzu.

## Základní a rozšiřující části kapitol

Většina kapitol je rozdělena na dvě části. **Základní část** obsahuje látku, kterou je třeba zvládnout, a končí samostatným cvičením (bez řešení) a shrnutím. Pod ní najdete **rozšiřující část**, která je v obsahu zanořena pod základní částí a jejíž název obsahuje slovo „rozšíření“.

{% hint style="warning" %}
Rozšiřující sekce jsou **NEPOVINNÉ**. Slouží pouze jako doplňující studijní materiál pro ty, kdo se chtějí danému tématu věnovat do větší hloubky. Pro splnění kurzu je není nutné číst ani znát.
{% endhint %}

Rozšiřující části jsou záměrně stručnější než základní, neobsahují cvičení a navazují na to, co jsme si ukázali v základní části. Pokud zjistíte, že vám základní látka dělá potíže, věnujte se raději jí; k rozšiřujícím částem se můžete kdykoli vrátit později.

## Ukázkové příklady

Ke kurzu patří spustitelné příklady. Všechny ukázky kódu z kapitol jsou k dispozici jako jeden projekt .NET ve složce `examples` v [repozitáři kurzu na GitHubu](https://github.com/Engin1980/7prcs-gitbook/tree/master/examples). Řešení `Priklady.sln` obsahuje konzolový projekt `Priklady`, v němž každý blok kódu z kapitoly odpovídá jednomu souboru `KapNN/PrikladMM.cs`. Číslo `NN` je číslo kapitoly a `MM` pořadí ukázky v ní, přičemž ukázky se číslují v pořadí, v jakém se v kapitole objevují (nejprve základní část, poté rozšiřující). Úvodní komentář každého souboru uvádí, ke které části kapitoly ukázka patří. Praktické kapitoly ve složce `practical` nemají v tomto projektu vlastní ukázky.

K sestavení a spuštění potřebujete nainstalovanou sadu **.NET SDK** ve verzi odpovídající cílové platformě projektu (viz `TargetFramework` v souboru `Priklady.csproj`); stáhnout ji můžete z [oficiálních stránek .NET](https://dotnet.microsoft.com/download). Instalaci vývojového prostředí popisují kapitoly v části Basics. Repozitář získáte pomocí nástroje Git (`git clone`), nebo jej stáhnete jako archiv ZIP z GitHubu. Poté v příkazové řádce přejděte do kořenové složky repozitáře a postupujte podle následujících příkazů.

```powershell
# Ověření, že se všechny ukázky přeloží
dotnet build examples/Priklady.sln

# Výpis seznamu všech ukázek a jejich čísel
dotnet run --project examples/Priklady

# Spuštění jedné ukázky: kapitola 5, ukázka 3
dotnet run --project examples/Priklady -- 5 3
```

Příkaz `dotnet build` ověří, že se projekt přeloží bez chyb. Samotné spuštění bez parametrů vypíše seznam všech dostupných ukázek seskupených podle kapitol, takže zjistíte, jaká čísla použít. Dvě čísla za dvojicí pomlček určují kapitolu a ukázku, kterou chcete spustit. Příkazy fungují stejně v PowerShellu i v shellu na Linuxu a macOS. Pokud pracujete ve Visual Studiu, můžete místo toho otevřít soubor `Priklady.sln` a spustit projekt `Priklady` s parametry zadanými ve vlastnostech ladění.

Ukázky se **nikdy nespouštějí hromadně**, vždy spouštíte jen jednu vybranou. Některé z nich totiž čekají na vstup z klávesnice nebo na událost a jedna z ukázek stahuje webové stránky z internetu. Ukázky pracující se soubory běží v dočasné složce, takže nezasahují do souborů v repozitáři.

{% hint style="info" %}
Příklady jsou určeny k experimentování. Doporučujeme je nejen spustit, ale také upravit a sledovat, jak se změní výsledek. Právě tak se látka naučíte nejlépe.
{% endhint %}

## Jak s kurzem pracovat

Kapitoly na sebe navazují, proto je nejvhodnější procházet je v pořadí uvedeném v obsahu. Každou základní část si přečtěte, odpovídající ukázky si spusťte a nakonec vypracujte samostatné cvičení. Teprve pokud vám zbývá čas a zájem, podívejte se na nepovinnou rozšiřující část. Pro oficiální a vždy aktuální informace o jazyce a platformě používejte [dokumentaci na Microsoft Learn](https://learn.microsoft.com/dotnet/csharp/).

## Poznámky, nesrovnalosti

Pokud naleznete jakoukoliv chybu, nesrovnalost nebo nejasnost, neváhejte se obrátit na vyučujícího kurzu nebo ji nahlásit přes MS Teams.
