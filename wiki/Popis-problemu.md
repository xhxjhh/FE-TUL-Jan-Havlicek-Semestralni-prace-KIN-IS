# Popis problému

## Zadání

Cílem semestrální práce je vytvořit **simulátor letištního radaru**. Jde o radar
zobrazený v textové konzoli, který ukazuje letadla ve vzduchu. Hráč musí letadla
navádět na přistávací plochu. Letadla se nesmí srazit a musí včas přistát.

## Cíl hry

Navést **všechna letadla** bezpečně na přistávací plochu dříve, než jim dojde
palivo.

## Pravidla

- Hráč v každém tahu zadá příkaz (nebo více příkazů) a určí, kterým směrem se
  dané letadlo posune.
- Každý odehraný tah představuje **jeden časový okamžik** – všem letadlům ve
  vzduchu při něm ubývá palivo (časový limit).
- Letadlo **nesmí opustit prostor radaru**.
- Letadlo **nesmí vletět na překážku** (`#`) – náraz znamená havárii.
- Dvě letadla **se nesmí ocitnout na stejné buňce** – jinak dojde ke srážce.
- Letadlo, kterému **dojde palivo**, havaruje.
- Hra končí **výhrou** (všechna letadla přistála), nebo **neúspěchem**
  (srážka, náraz do překážky nebo dojití paliva).

## Zvolená varianta obtížnosti

Ze zadávaných možností (tahová hra, hra v reálném čase, hra na časový limit) byla
zvolena varianta **hra na časový limit**. Čas je reprezentován **palivem** –
každé letadlo má omezený počet tahů, po jejichž vyčerpání havaruje. Hráč tak musí
plánovat pohyby efektivně a nemůže si dovolit zbytečné čekání.

## Skóre

Po skončení hry se vypočítá skóre:

- **100 bodů** za každé úspěšně přistálé letadlo,
- **+2 body** za každou ušetřenou jednotku paliva (součet paliva přistálých
  letadel).

Nejlepší dosažené skóre se v rámci jednoho spuštění programu pamatuje.
