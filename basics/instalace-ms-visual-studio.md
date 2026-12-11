---
description: Tento tutorial popisuje postup instalace MS Visual Studia (MSVS) .
---

# Instalace MS Visual Studio

## Stažení MSVS

Otevřeme stránku MSVS - [https://visualstudio.microsoft.com/cs/](https://visualstudio.microsoft.com/cs/). Vybereme "Visual Studio IDE" a požadovanou edici:

* **Community** edice je zdarma a není třeba pro ni dále získat klíč. Pro naši výuku dostačuje.
* **Professional** edice je pro samostatné vývojáře a malé týmy. Je k dispozici jako Trial, poté je třeba ji zakoupit
* **Enterprise** edice je pro větší firmy a organizace. Je k dispozici jako Trial, poté je třeba ji zakoupit. Nicméně, jako studenti KIP máte s aktivovaným Office365 možnost stáhnout si a nainstalovat licenční klíč validní po dobu Vašeho studia na KIP (viz další podsekce).

Instalátor ve formě bootstrapu má pouze cca 1.7MB. K samotné instalaci MSVS je třeba mít připojení k internetu. Instalátor stáhneme a spustíme (viz popis níže).

### Registrace MSVS Professional/Enterprise

Otevřeme stránku "Azure Dev Tools For Teaching" - [https://azureforeducation.microsoft.com/devtools](https://azureforeducation.microsoft.com/devtools). Přihlásíme se účtem pro Office 365 (nutno mít aktivovaný účet v portálu OU).&#x20;

Po přihlášení vybereme v menu nalevo položku "Software" a do vyhledácího pole u software (pozor - **ne** do pole nahoře uprostřed stránky) zadáme "Visual Studio".

![](<../.gitbook/assets/msvs download find.jpg>)

Vybereme požadovanou verzi a edici MSVS. Po kliku na ni se vpravo otevře nové okno s tlačítkem "Zobrazit klíč". Po stisku získáme aktivační klíč, který si uschováme a po instalaci a zadání vložíme do MSVS.

{% hint style="info" %}
V případě potřeby zde také najdeme instalátor na MSVS ke stažení.
{% endhint %}

![](<../.gitbook/assets/msvs download key.jpg>)

## Instalace MSVS

Spustíme instalátor. Instalátor po pár proklicích zobrazí hlavní obrazovku s výběrem funkcionalit.&#x20;

![](<../.gitbook/assets/msvs install.jpg>)

Zaškrtneme položky:

1. Vývoj desktopových aplikací pomocí .NET
2. Ukládání a zpracování dat
3. (Volitelné) Vyberte si jakékoliv další položky, které byste chtěli vyzkoušet - například Vývoj pro ASP.NET a web, či jiné.&#x20;

Jednotlivé části se dají dodatečně doinstalovat podle potřeby.

{% hint style="warning" %}
Před pokračování je ještě maximálně vhodné změnit jazyk VS na jazyk angličtiny:

* Přepneme na záložku "Jazykové sady" a zaškrtneme angličtinu. Češtinu můžeme ponechat, či odškrtnout
{% endhint %}

![](<../.gitbook/assets/msvs language.jpg>)

Pokračujeme tlačítkem "Nainstalovat" a vyčkáme dokončení instalace.

## Aktivace licence

Pokud nás k tomu MSVS nevyzve samo, je možno aktualizovat licenci a vložit aktivační klíč po spuštění MSVS přes menu "Help => About Microsoft Visual Studio" a tlačítko "License Status".
