# Pravidla tvorby studijní opory

Tento dokument shrnuje obecná pravidla, podle kterých vznikl tento kurz (Python a jeho knihovny). Slouží jako zadání pro tvorbu **nové studijní opory na jiné téma ve stejném stylu**. Je psaný tak, aby šel zkopírovat do nového repozitáře a předat autorovi (nebo Claude Code) spolu s osnovou nového tématu. Referenčními ukázkami stylu je `.instructions/example.md`.

Pravidla jsou rozdělena na část **A (univerzální)**, která platí vždy, a část **B (specifická pro tento kurz)**, kterou je při přenosu na nové téma třeba upravit.

## Postup práce

1. Vezmi osnovu kapitoly (seznam bodů) a zpracuj **každý bod**. Bod můžeš zpracovat jako oddíl, nebo můžeš vhodně oddíly vnořovat do sebe pro lepší přehlednost. Pokud ti to přijde vhodné, můžeš související body vložit do jednoho oddílu nebo rozsáhlejší bod sestrojit jako několik oddílů či pododdílů.
2. Pokud je zadání nejasné (rozsah, úroveň studentů, chybějící bod osnovy, volba nástroje), **nejdřív se doptej**, nehádej.
3. Piš jen tu část, která byla zadána (např. jen základní, nebo jen rozšiřující část).
4. Před úpravou repozitáře synchronizovaného s GitBookem proveď `git pull`. Commity `GITBOOK-N: ...` pocházejí z webového editoru a mohou měnit stránky i `SUMMARY.md`.
5. Po napsání kapitoly zkontroluj, že je zapsána v obsahu (`SUMMARY.md`) a že osnova v `README.md` i pracovní kopie osnovy jsou konzistentní.

## A. Univerzální pravidla

### A1. Jazyk a tón

- Text je **výkladový, určený studentům**, psaný v **první osobě množného čísla** („podíváme se“, „ukážeme si“, „vytvoříme“), případně s oslovením „vy“ („vyzkoušejte“, „zvolili jste“). Piš spisovně, bez familiárnosti a bez humoru na úkor obsahu.
- Používej **celé věty a souvislé odstavce**. Odrážkové seznamy minimalizuj; vzorová kapitola žádné nemá (kromě kódu a stromů). Číslovaný seznam je přípustný jen pro zadání cvičení.
- Odstavec má jednu myšlenku. Typický vzorec: **co to je → proč to existuje → ukázka → vysvětlení výsledku → upozornění na past**.
- Každý příklad kódu **vysvětli slovy** před ním nebo po něm. Kód nikdy nestojí sám bez komentáře.
- Vysvětluj vztahy a důvody („proč“), ne jen výčet funkcí. Cílem není zapamatovat si všechno, ale pochopit, k čemu věc slouží a kdy po ní sáhnout.
- Nepředpokládej víc, než student zná z předchozích kapitol; na dřívější látku odkazuj („připomíná to myšlenku z první kapitoly“, „stejně jako u seznamů“).
- Nové cizojazyčné pojmy uváděj česky a anglický ekvivalent přidej v závorce nebo kurzívou, pokud je běžnější (*bytecode*, *end of life*, *broadcasting*).

### A2. Struktura kapitoly

Každá kapitola má tuto kostru:

```text
# Název kapitoly
<úvodní odstavec>

## Oddíl odpovídající 1. bodu osnovy
### (pododdíl, jen pokud je potřeba)
## Oddíl odpovídající 2. bodu osnovy
...
## Samostatné cvičení      (jen u základní části knihovních kapitol, viz B3)
## Shrnutí
```

- **Úvodní odstavec** (jeden souvislý odstavec, 4–8 vět) říká: v jaké situaci nastává problém, který téma řeší, co nabízí a **co všechno kapitola pokrývá**, přibližně v pořadí oddílů. Nezačíná nadpisem „Úvod“.
- **Oddíly `##`** odpovídají bodům osnovy 1:1 a ve stejném pořadí. Pododdíly `###` slouží k členění uvnitř oddílu. Hlubší úroveň než `###` nepoužívej.
- Nadpisy jsou česky, začínají velkým písmenem, **bez číslování** a bez tečky. Název funkce nebo příkazu patří do nadpisu jen v rozšiřujících kapitolách v závorce (např. `## Podmíněný výběr (where)`) nebo v kódovém formátu.
- Extra užitečné oddíly nad rámec osnovy jsou povolené (instalace, verzování, srovnání nástrojů), ale vkládají se tam, kam logicky patří.
- Oddíly na sebe **navazují** a odkazují na sebe dopředu i zpětně („o kterých bude řeč dále“, „jak uvidíme dále“, „viz rozšiřující část“). Nové pojmy se nepoužívají dřív, než jsou vysvětleny, nebo se u nich výslovně slíbí vysvětlení.
- **Shrnutí** (`## Shrnutí`) je **jeden souvislý odstavec**, který v pořadí kapitoly znovu projde všechny klíčové pojmy a funkce (kódové názvy v `zpětných apostrofech`). Nepřináší nic nového. U základní části končí odkazem na obsah rozšiřující části.

### A3. Zvýraznění a terminologie

- **Tučně** se zvýrazní klíčový pojem při **prvním zavedení** (**virtuální prostředí**, **broadcasting**), jen jednou.
- *Kurzívou* se píší anglické termíny a cizí slova.
- `Zpětné apostrofy` se používají pro názvy funkcí, metod, příkazů, souborů, složek, parametrů a hodnot.
- Odborný termín se v celém textu používá **jednotně**; nepřepínej mezi synonymy.
- Nepiš tvrdé, rychle zastarávající údaje (nejnovější verze, data konce podpory, ceny). Místo toho **odkaž na oficiální zdroj** (stránka verzí, dokumentace). Číslo verze se uvádí jen jako příklad a text říká, že je ilustrativní.

### A4. Ukázky kódu

- Používej fenced bloky s označením jazyka: ```` ```python ````, ```` ```console ````, ```` ```powershell ````, ```` ```toml ````, ```` ```text ```` (pro stromy složek a ukázky výstupu).
- Příklady jsou **krátké, samostatně spustitelné a postupně narůstají**. Importy ukaž na začátku první ukázky a předpokládej je dál (rozšiřující kapitola to výslovně řekne v úvodu).
- **Komentáře v kódu jsou česky.** Výsledek výrazu se píše do komentáře za řádek (`print(a + b)   # [11 22 33 44]`), delší výstup do samostatného bloku ```` ```text ````.
- Všechny identifikátory (třídy, proměnné, metody, vlastnosti, výčtové hodnoty apod.) jsou **anglicky** (`circleArea`, `temperatures`, `name`, `age`), stejně jako názvy API. **Komentáře v kódu zůstávají česky**. Řetězcová data v ukázkách mohou být česky a mohou obsahovat diakritiku (`"Tomáš"`). Stejná pravidla platí pro názvy v textu mezi zpětnými apostrofy.
- Datové příklady jsou z běžného života a snadno pochopitelné (teploty, platy, studenti, účty, měna), vymyšlené a malé.
- Chybu, která nastane, ukaž zakomentovaným řádkem s typem chyby (`# bod[0] = 10   # TypeError`).
- Ukázky ukazují **pythonovský / idiomatický** způsob a případně ho porovnávají s méně vhodným.
- Příkazy pro příkazovou řádku preferují Windows (PowerShell) a **doplňují varianty pro Linux/macOS**, kde se liší (viz A5, záložky).

### A5. Prvky GitBook Markdownu

Obsah se publikuje přes GitBook, proto se využívají jeho bloky všude, kde zlepšují text. Jinak se použije standardní Markdown.

- **Hinty** `{% hint style="..." %} ... {% endhint %}` mají krátký obsah (1–3 věty) a jasně vymezené použití:
  - `info` – doplňující souvislost, srovnání, praktická rada, upřesnění („Rozdíl mezi `arange` a `linspace`…“),
  - `warning` – častá chyba nebo past, na kterou začátečníci narážejí (řez není kopie, zapomenuté PATH, zastínění modulu),
  - `danger` – vážné riziko: ztráta dat, bezpečnost, nebezpečná výchozí hodnota,
  - `success` – potvrzení správného postupu nebo osvědčená praxe (použij střídmě).
  Hint nenahrazuje výklad; hlavní myšlenka patří do běžného textu.
- **Záložky** `{% tabs %}` / `{% tab title="..." %}` se používají pro **varianty podle prostředí** (Windows / macOS / Linux, PowerShell / bash, dvě alternativní knihovny). Text před záložkami řekne, že se přepíná podle zvoleného prostředí.
- **Bloky kódu s názvem souboru** `{% code title="soubor.py" %} ... {% endcode %}` se používají u ukázek, které představují **celý soubor** (konfigurace, modul, `requirements.txt`).
- Další bloky (rozbalovací sekce, odkazy na stránky) použij, pokud text zjevně zpřehlední; v současných kapitolách se nepoužívají a nejsou nutné.
- Odkazy na externí zdroje piš jako běžné Markdown odkazy, na oficiální stránky. Odkazy mezi kapitolami piš relativními cestami.

### A6. Diagramy

- Schémata a diagramy se kreslí v **Mermaidu** (```` ```mermaid ````), **nikdy jako ASCII art**. Výjimkou jsou stromy složek (```` ```text ````).
- Typicky `flowchart LR` (nebo `TB`), popisky česky v uvozovkách: `A["Zdrojový kód"] --> B["Kompilátor"]`. Srovnání dvou přístupů se kreslí pomocí dvou `subgraph`. Rozhodovací postupy pomocí `{...}` uzlů s větvemi „ano“/„ne“.
- Diagram se vkládá po odstavci, který tutéž věc vysvětluje slovy, a text na něj odkazuje („shrnuje následující schéma“). Diagram nikdy nenahrazuje výklad.
- Na konci kapitoly s procesem je vhodné ukázat **typický postup celé práce** jedním schématem.

### A7. Obrázky a zástupné texty

Tam, kde by pomohl obrázek nebo snímek obrazovky (okno IDE, dialog instalátoru, výsledný graf, vysvětlující ilustrace), **vlož viditelný zástupný odstavec**, aby šly obrázky doplnit později. Obrázek nikdy nevynechávej bez zástupce. Pokud lze, používej raději Mermaid schémata než obrázky.

Formát (vždy na samostatném odstavci, hned za odstavcem nebo blokem kódu, který ilustruje):

```text
TODO: obrázek – Prompt: "<anglický prompt: co je zobrazeno, styl, rozložení, popisky česky>"
```

Pravidla pro prompt:

- celý, krátký a samostatně použitelný pro generátor obrázků, **psaný anglicky**,
- uvádí **styl** (*flat vector illustration/infographic*, *screenshot*, *clean educational diagram*, tmavé/světlé téma),
- popisuje **rozložení** a barevné zvýraznění (šipky, rámečky, zvýrazněné prvky),
- uvádí **popisky v češtině** (`Czech labels 'Buňka s kódem'`),
- u screenshotů říká, jaké prostředí a co je vidět; u bannerů může výslovně říkat „no text“.

Prostý popis bez promptu je **nepřípustný**. Hotový obrázek nahradí `TODO` zápisem `![popis](<relativní cesta>/imgs/<soubor>.png)`. Obrázky leží v kořenové složce `imgs/`, odkazuje se na ně relativní cestou (`../imgs/x.png` z kapitoly o úroveň níž, `../../imgs/x.png` o dvě úrovně níž). Existuje-li anglická varianta, má v názvu příponu `-eng`.

### A8. Obsahová přesnost

- Vysvětluj správně i za cenu zjednodušení: když je zjednodušení, řekni to („správněji je třeba říci, že…“). Pro případnou poznámku při zjednodušené použij **hint** info s vysvětlením a případným odkazem na web, kde lze nalézt úplné přesdtavení.
- Upozorňuj na rozdíly proti dříve probranému (lišící se chování oproti seznamům, oproti SQL, oproti jinému nástroji).
- Uváděj praktická doporučení („pro nový projekt použijte…“) a **zdůvodni je**.
- Zmiň omezení a okrajové případy jen tehdy, když se s nimi student pravděpodobně setká. Zase je můžeš zminit jen pomocí hintu info.

### A9. Odkazy na studijní prameny a literaturu

- Když se zmiňuje nějaké komplexní téma, které je zmíněno pouze v základu a zasloužilo by delší popis, zkus najít zdroj na internetu a přidej do textu na něj link přes HINT INFO. Při hledání zdrojů se nejdříve snaž dívat na stránky microsoftu a Microsoft Learn.
- Pokud se nějaká témata v textu na sebe navzájem odkazují, napiš do textu odkaz s referencí na jinou část studijní opory.

## B. Pravidla specifická pro tento kurz (při změně tématu upravit)

### B1. Jazyk a prostředí

- Jazyk textu: **čeština**. Při změně jazyka kurzu přepiš pouze A1 a příklady v A4, struktura zůstává.
- Platforma pro příklady: **Windows (PowerShell) jako primární**, Linux/macOS jako doplněk.
- Technologie v příkladech: C# / .NET 10.

### B2. Rozdělení obsahu knihovních kapitol

U kapitol věnovaných knihovně platí dělení z `.instructions/content-notes.md`: 8–14 základních pojmů, rozsah zhruba na tříhodinovou kapitolu, **plné zpracování** (výklad + příklady + diagramy + cvičení). Cílem je, aby student pochopil, k čemu knihovna slouží, jak se používá a co s ní dokáže.

Pokud je uvedeno u kapitoly, že má obsahovat rozšiřující část, implementuj ji následovně:
- **Rozšiřující část**: stručnější přehled dalších možností, inspirace a podklad pro samostatné studium. Je to samostatná podstránka zanořená pod knihovnou v `SUMMARY.md`.

### B3. Prvky podle typu části

**Základní část knihovny** navíc obsahuje:

- na konci před Shrnutím oddíl **„Samostatné cvičení“**: číslovaný seznam 4–6 úkolů, které na sebe navazují nad jedním společným malým datasetem a procvičují látku v pořadí kapitoly. **Bez řešení**; zadání říká, jaká data si student vytvoří, a ponechává mu volnost ve vymýšlení hodnot,
- jedno schéma typického pracovního postupu (Mermaid) ke konci kapitoly, pokud knihovna proces má,
- Shrnutí končící odkazem na rozšiřující část („najdete v rozšiřující části“).

**Rozšiřující část** má vlastní kostru:

```text
# Název knihovny - Extended

> Rozšiřující část je nepovinná a slouží pouze jako další informační zdroj pro studenty.

<úvodní odstavec: na co navazuje, že nejde o nezbytné minimum, co kapitola probírá,
 a že ukázky předpokládají naimportovanou knihovnu>

## Téma (funkce)
...
## Shrnutí
```

- Oddíly jsou kratší, ukázky stručnější, **cvičení se nepíší**.
- Nadpisy oddílů mohou obsahovat název funkce v závorce.
- Navazuje na základní část odkazy typu „v základní části jsme viděli…“.

**Kapitoly o jazyce a prostředí** (ekosystém .NET, jazyk C#) používají stejnou kostru jako základní část, ale bez povinného cvičení a bez rozdělení na základní/rozšiřující část.

### B4. Soubory a navigace

**Všechny soubory pro dané kapitoly už jsou v obsahu i ve složkách vytvořeny. Musíš sám podle názvu tématu namapovat cílový soubor a obsah psát do něj. Pokud si nejsi jistý, do kterého souboru máš zapisovat, doptej se.**

- Názvy souborů jsou **malá písmena, ASCII, spojovníky**, slug českého názvu bez diakritiky (`funkce-a-jejich-volani.md`).
- Každá nová stránka musí být zapsána v `SUMMARY.md` (sekce jsou nadpisy `##`, oddělené `***`; rozšiřující stránka je odsazena pod knihovnou, titulek „<Knihovna> - Extended“).
- Při přidání, přejmenování nebo přeřazení kapitoly drž konzistentní: `SUMMARY.md`, osnovu v `README.md` (číslované přehledy kapitol s krátkým popisem a odkazem „Přejít na kapitolu …“) a pracovní kopii osnovy v `.instructions/content.md`.
- Poznámky k tvorbě (tento dokument, osnovy, plány) žijí ve složce `.instructions/` a **nejsou publikovány**.

## Kontrolní seznam před odevzdáním kapitoly

- [ ] Každý bod osnovy má vlastní `##` oddíl ve správném pořadí.
- [ ] Úvod říká, co kapitola pokrývá a proč; závěr je jeden odstavec „Shrnutí“.
- [ ] Text je v souvislých odstavcích, bez zbytečných odrážek.
- [ ] Každý klíčový pojem je při prvním použití **tučně**, anglický ekvivalent je uveden.
- [ ] Každý příklad kódu je vysvětlen slovy; komentáře a identifikátory odpovídají A4.
- [ ] Schémata jsou v Mermaidu, ne v ASCII.
- [ ] Na vhodných místech jsou hinty (správný styl) a záložky pro varianty prostředí.
- [ ] Všude, kde by pomohl obrázek, je `TODO: obrázek – Prompt: "…"` s anglickým promptem a českými popisky.
- [ ] Žádná natvrdo zapsaná „nejnovější“ verze ani datum; místo toho odkaz na oficiální zdroj.
- [ ] Kapitola je v `SUMMARY.md`, osnova v `README.md` a `.instructions/content.md` je konzistentní.
- [ ] Název souboru je ASCII slug; relativní cesty k obrázkům a kapitolám fungují.
