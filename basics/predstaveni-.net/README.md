# Představení .NET

Při tvorbě aplikací nestačí znát jen programovací jazyk. Potřebujeme také prostředí, které náš program přeloží, spustí, bude spravovat jeho paměť a poskytne mu hotové knihovny pro běžné úlohy, jako je práce se soubory, sítí nebo databází. Právě takové prostředí nabízí platforma **.NET**. V této kapitole si nejprve projdeme její historii a řekneme si, co .NET je a k čemu slouží. Vysvětlíme, jak se liší .NET Framework, .NET Core a moderní .NET a jak se orientovat v číslech verzí. Poté se podíváme na architekturu platformy a na její klíčové části: běhové prostředí CLR, mezijazyk CIL, kompilaci za běhu (JIT) a správu paměti pomocí Garbage Collectoru. Kapitolu uzavřeme přehledem komponent platformy, podporovaných jazyků, místem jazyka C# v celém ekosystému a možnostmi, jaké .NET nabízí pro vývoj aplikací.

## Historie a vývoj platformy .NET

Platforma .NET vznikla na přelomu tisíciletí ve společnosti Microsoft. První verze **.NET Framework** vyšla v roce 2002 a měla být odpovědí na rostoucí význam webových aplikací a na konkurenci platformy Java. Přinesla společné běhové prostředí, rozsáhlou knihovnu tříd a nový jazyk C#. Po dlouhou dobu byla určena pouze pro operační systém Windows.

Postupem času se ukázalo, že vázanost na Windows je omezením. Svět se přesunul k serverům s Linuxem, kontejnerům, cloudu a mobilním zařízením. Microsoft proto kolem roku 2016 představil **.NET Core**, nově napsanou, otevřenou (_open source_) a multiplatformní variantu, která běží na Windows, Linuxu i macOS. Od verze 5 se tato větev jmenuje jednoduše **.NET** a stala se hlavní linií vývoje. Původní .NET Framework zůstává jen jako starší platforma, která se udržuje kvůli existujícím aplikacím, ale už se výrazně nerozvíjí. Vývoj a nejdůležitější vydané verze shrnuje následující časová osa.

```mermaid
timeline
    title Vývoj platformy .NET
    2002 : .NET Framework 1.0 : pouze Windows
    2005 : .NET Framework 2.0
    2007 : .NET Framework 3.5
    2010 : .NET Framework 4.0
    2016 : .NET Core 1.0 : multiplatformní, open source
    2019 : .NET Framework 4.8 : poslední verze Frameworku
         : .NET Core 3.1
    2020 : .NET 5 : sjednocená platforma
    2021 : .NET 6 (LTS)
    2023 : .NET 8 (LTS)
    2025 : .NET 10 (LTS)
```

## Co je .NET a k čemu slouží

**.NET** je vývojová platforma, tedy ucelený soubor nástrojů, knihoven a běhového prostředí, který slouží k vytváření a spouštění aplikací. Neobsahuje jen jazyk, ale také kompilátor, běhové prostředí, rozsáhlou knihovnu hotových tříd a nástroje příkazové řádky. Programátor se díky tomu nemusí starat o to, jak přesně pracovat s pamětí nebo jak komunikovat s operačním systémem, a může se soustředit na řešení vlastního problému.

Pomocí .NET lze vytvářet velmi různé typy aplikací: konzolové programy, desktopové aplikace s grafickým rozhraním, webové aplikace a webová API, služby běžící na serveru, mobilní aplikace, hry nebo programy pro cloud a internet věcí. Společné prostředí a knihovny umožňují znalosti i kód mezi těmito oblastmi sdílet.

## Rozdíl mezi .NET Framework, .NET Core a moderním .NET

Pojmenování platformy je pro začátečníky matoucí, proto si ho shrňme. **.NET Framework** je původní platforma pouze pro Windows, jejíž poslední hlavní řada nese číslo 4.x. **.NET Core** byla první multiplatformní verze, která existovala v řadách 1.0 až 3.1. **Moderní .NET** označuje verze od 5 výše. Vynechání slova „Core“ i přeskočení čísla 4 bylo záměrné: číslo 4 se vynechalo, aby nevznikla záměna s .NET Frameworkem 4.x.

Pro nový projekt je správnou volbou vždy moderní .NET. .NET Framework se používá jen tehdy, když udržujeme starší aplikaci, která na něm závisí. V tomto kurzu budeme používat moderní .NET, konkrétně verzi 10.

### Verze .NET a jejich vzájemná kompatibilita

Moderní .NET vydává novou hlavní verzi pravidelně jednou za rok, obvykle v listopadu. Verze se dělí na dva druhy. Verze s dlouhodobou podporou (**LTS**, _Long Term Support_) mají podporu zhruba tři roky a hodí se pro produkční nasazení. Verze s krátkou podporou (**STS**, _Standard Term Support_) jsou podporovány kratší dobu a slouží jako rychlejší cesta k novým funkcím. Aktuální přehled vydání a konce podpory najdete na stránce [dotnet.microsoft.com/platform/support/policy](https://dotnet.microsoft.com/platform/support/policy/dotnet-core).

Aplikace vytvořená pro starší verzi zpravidla funguje i po přechodu na novější verzi s minimálními úpravami, protože se Microsoft snaží zachovat zpětnou kompatibilitu. Naopak aplikace vytvořená pro novější verzi na starším běhovém prostředí běžet nemusí, protože může používat funkce, které tam ještě neexistují. Jednotlivé verze lze navíc nainstalovat vedle sebe a každá aplikace používá tu, pro kterou byla určena.

{% hint style="warning" %}
.NET Framework 4.x a moderní .NET nejsou vzájemně zaměnitelné. Starší aplikaci pro .NET Framework nelze jednoduše spustit na moderním .NET, často je nutná úprava kódu a knihoven.
{% endhint %}

## Architektura platformy .NET

Architektura .NET je vrstvená. Nejníže leží operační systém, nad ním **běhové prostředí** (_runtime_), které spouští a řídí naše programy. Nad běhovým prostředím stojí **knihovna základních tříd** s hotovými typy pro běžné úlohy. Nejvýše pak leží aplikační modely, například pro konzolové, webové nebo desktopové aplikace, a samotný kód programátora. Všechny jazyky platformy .NET sdílejí stejné běhové prostředí i knihovny, a proto spolu mohou snadno spolupracovat.

```mermaid
flowchart TB
    A["Vaše aplikace (C#, F#, VB)"] --> B["Aplikační modely (konzole, web, desktop, mobil)"]
    B --> C["Knihovna základních tříd"]
    C --> D["Běhové prostředí CLR"]
    D --> E["Operační systém (Windows, Linux, macOS)"]
```

TODO: obrázek – Prompt: "Flat vector infographic of the layered .NET architecture, from bottom to top: operating system, runtime, base class library, application models, user application. Clean educational style, light background, Czech labels 'Operační systém', 'Běhové prostředí', 'Knihovna tříd', 'Aplikace'."

## Common Language Runtime (CLR)

**Common Language Runtime** (CLR) je běhové prostředí platformy .NET, tedy „motor“, který spouští naše programy. Stará se o načtení programu, jeho překlad do strojových instrukcí, správu paměti, zpracování výjimek a kontrolu bezpečnosti typů. Díky tomu, že se o tyto činnosti stará CLR, nemusí je programátor řešit sám. Kód, který běží pod správou CLR, se označuje jako **spravovaný kód** (_managed code_). Protože CLR existuje pro různé operační systémy, může stejný program běžet na Windows, Linuxu i macOS.

## Common Intermediate Language (CIL / IL)

Kompilátor C# nepřekládá zdrojový kód přímo do strojového kódu konkrétního procesoru. Místo toho vytvoří **Common Intermediate Language** (CIL, zkráceně IL), tedy mezijazyk nezávislý na platformě. Podobá se _bytecode_ z Javy. Výsledek se uloží do souboru s příponou `.dll` (knihovna) nebo `.exe` (spustitelný program), který kromě IL obsahuje i popis typů, tzv. _metadata_. Protože všechny jazyky .NET překládají do stejného IL, mohou spolu snadno spolupracovat, například knihovna napsaná v C# může být použita z programu ve F#.

## Just-In-Time kompilace (JIT)

Procesor IL nerozumí, proto je nutné jej před provedením přeložit na strojový kód. Tento překlad provádí **JIT kompilátor** (_Just-In-Time_) uvnitř CLR, a to až za běhu programu. Každá metoda se přeloží při svém prvním zavolání a výsledek se uchová, takže při dalších voláních už se nepřekládá znovu. Výhodou je, že se kód přeloží pro skutečný procesor, na kterém běží, a lze použít jeho případné speciální možnosti. Cenou je mírně pomalejší start aplikace. Celý postup od zdrojového kódu po spuštění ukazuje následující schéma.

```mermaid
flowchart LR
    A["Zdrojový kód (.cs)"] --> B["Kompilátor C#"] --> C["IL v souboru .dll / .exe"] --> D["JIT kompilátor v CLR"] --> E["Strojový kód"] --> F["Procesor"]
```

## Garbage Collector (GC)

V jazycích jako C nebo C++ musí programátor sám uvolňovat paměť, kterou již nepotřebuje, a chyby při tom patří k nejčastějším příčinám pádů a bezpečnostních problémů. V .NET tuto práci převzal **Garbage Collector** (GC), tedy správce paměti, který je součástí CLR. Objekty vytváříme operátorem `new` a GC pravidelně vyhledává ty, na které už nikdo neodkazuje, a jejich paměť uvolní. Programátor se tak o uvolňování paměti nestará. Je však dobré vědět, že okamžik uvolnění neurčujeme my, ale rozhoduje o něm GC. Více o paměti a životním cyklu objektů se dozvíme v kapitole o datových typech.

{% hint style="info" %}
GC uvolňuje pouze paměť. Jiné prostředky, například otevřené soubory nebo síťová spojení, je třeba uvolňovat vlastním kódem, o čemž bude řeč u práce se soubory.
{% endhint %}

## Základní komponenty platformy .NET

Platforma .NET se skládá z několika částí, které spolu spolupracují. Základem je již zmíněné běhové prostředí CLR a knihovna základních tříd, která poskytuje typy pro texty, kolekce, práci se soubory, sítí a mnoho dalšího. K tomu patří **kompilátory** jazyků, které překládají zdrojový kód do IL, a **.NET SDK** (_Software Development Kit_), tedy sada nástrojů pro vývoj včetně příkazu `dotnet`. Doplňují je správce balíčků **NuGet**, ze kterého lze stahovat knihovny třetích stran, a aplikační frameworky pro konkrétní typy aplikací, například ASP.NET Core pro web. Podrobněji se na tyto části podíváme v rozšiřující části.

## Programovací jazyky podporované platformou .NET

.NET není vázán na jeden jazyk. Oficiálně jej podporují tři jazyky: C#, F# a Visual Basic .NET. Čtvrtým, jen na Windows dostupným jazykem je C++/CLI. Kromě nich existují jazyky třetích stran. Všechny jazyky se překládají do stejného IL a sdílejí stejné knihovny, takže například knihovnu napsanou v F# lze použít v programu v C#. Jednotlivé jazyky si nyní představíme podrobněji.

**C#** je hlavní jazyk platformy, vyvíjí jej přímo Microsoft a nové vlastnosti platformy se objevují nejdříve v něm. Je objektově orientovaný, staticky typovaný a postupně převzal i prvky funkcionálního programování, například lambda výrazy, LINQ a porovnávání podle vzorů. Pro začátečníky je zajímavý tím, že má největší množství výukových materiálů, knihoven a nástrojů, a kdo se jej naučí, může tvořit weby, desktopové i mobilní aplikace, hry i služby v cloudu.

**F#** je funkcionální jazyk, v němž se program skládá především z funkcí a neměnných dat, a ne z tříd a měnitelného stavu. Má silné odvozování typů, takže se typy píší jen zřídka, zápis je stručný a kompilátor často odhalí chyby, které by jiný jazyk propustil až do běhu. Hodí se pro matematické výpočty, zpracování dat, finančnictví a všude tam, kde je důležitá správnost. Lze jej bez problémů kombinovat s C# v jednom řešení.

**Visual Basic .NET** (VB.NET) je objektově orientovaný jazyk s pojmy bližšími běžné angličtině, například `If … Then … End If`. Nabízí stejné možnosti jako C#, jen v jiné syntaxi, a dlouho byl oblíben mezi vývojáři, kteří přicházeli od jazyka Visual Basic. Microsoft jej nadále udržuje, ale nevyvíjí pro něj nové jazykové konstrukce, takže pro nové projekty se obvykle volí C#. Setkáme se s ním hlavně ve starších firemních aplikacích.

**C++/CLI** umožňuje v jednom projektu spojit klasické C++ s typy a knihovnami .NET. Jeho hlavním využitím je **most mezi nativním kódem a .NET**, například když chceme zpřístupnit starou knihovnu v C++ aplikaci v C#, aniž bychom ji přepisovali. Pro běžné aplikace se nehodí a funguje jen na Windows.

{% hint style="warning" %}
Názvy se snadno zaměňují. **Visual Basic** (VB6), starší jazyk z doby před platformou .NET, a **Visual Basic .NET** jsou odlišné jazyky: VB.NET vznikl později jako objektový jazyk platformy .NET a se starým VB6 není kompatibilní. Podobně **C++** je klasický nativní jazyk, kdežto **C++/CLI** je jeho rozšíření určené pro platformu .NET, které se kompiluje do IL.
{% endhint %}



## C# jako hlavní programovací jazyk platformy

**C#** je moderní objektově orientovaný jazyk vytvořený speciálně pro platformu .NET. Je staticky typovaný, má syntaxi podobnou Javě a jazyku C, ale přináší řadu vlastních konstrukcí, například vlastnosti, delegáty a události nebo `async`/`await`. Je výchozím a nejlépe podporovaným jazykem platformy, proto se většina dokumentace, příkladů i knihoven píše právě v něm. Právě C# je také jazykem celého tohoto kurzu a podrobněji se mu budeme věnovat v samostatné kapitole.

Aby byl obrázek úplný, ukažme si nejjednodušší program v C#, který vypíše text do konzole:

```csharp
Console.WriteLine("Ahoj, světe");
```

Program se skládá z jediného příkazu. Třída `Console` pochází z knihovny základních tříd a její metoda `WriteLine` vypíše text a přejde na nový řádek. Tato zkrácená forma se nazývá _top-level statements_ a vysvětlíme ji v kapitole o jazyce C#.

## Vývojové možnosti platformy .NET

Platforma .NET nabízí nástroje pro řadu typů aplikací. **Konzolové aplikace** slouží pro jednoduché programy a pro výuku. **Webové aplikace a API** se vytvářejí pomocí ASP.NET Core, a to včetně rozhraní Blazor, které umožňuje psát webové uživatelské rozhraní v C#. Desktopové aplikace pro Windows lze psát pomocí **WinForms** nebo **WPF**. Mobilní a multiplatformní aplikace umožňuje vytvářet **.NET MAUI**. Dále lze vytvářet služby na pozadí, cloudové aplikace, hry například v prostředí Unity nebo programy pro internet věcí. S některými z těchto technologií se seznámíme v praktické části kurzu. Pro vývoj se nejčastěji používá Microsoft Visual Studio nebo Visual Studio Code, kterým se věnuje následující kapitola.

## Shrnutí

Platforma .NET vznikla jako .NET Framework pro Windows, později ji nahradila otevřená multiplatformní větev .NET Core a od verze 5 pokračuje pod názvem .NET. Slouží k tvorbě konzolových, webových, desktopových, mobilních i cloudových aplikací. Pro nové projekty se používá moderní .NET, jehož verze se dělí na LTS a STS a zpravidla jsou zpětně kompatibilní. Architektura je vrstvená: nad operačním systémem běží běhové prostředí CLR, které spravuje spuštěné programy, nad ním knihovna základních tříd a aplikační modely. Zdrojový kód se nejprve přeloží do mezijazyka IL, ten se za běhu pomocí JIT kompilátoru převádí na strojový kód a o uvolňování paměti se stará Garbage Collector. Platforma se skládá z CLR, knihoven, kompilátorů, SDK a správce balíčků NuGet. Podporuje jazyky C#, F# a Visual Basic, přičemž hlavním a nejpoužívanějším je C#. Další pojmy, například CTS, CLS, BCL, FCL, multiplatformní vývoj nebo rozdíl mezi SDK a Runtime, najdete v [rozšiřující části](predstaveni-.net-rozsireni.md).
