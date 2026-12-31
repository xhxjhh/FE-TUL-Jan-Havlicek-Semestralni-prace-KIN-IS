# Uživatelská příručka

## Požadavky

- Nainstalovaný **.NET SDK** (verze 10 nebo novější)
- Terminál (příkazová řádka) – Windows PowerShell, případně jiný

## Spuštění

V kořenovém adresáři repozitáře spusťte:

```
dotnet run --project LetistniRadar/LetistniRadar.csproj
```

## Hlavní menu

Po spuštění se zobrazí úvodní obrazovka s názvem hry a autorem a nabídka:

```
========================================
      SIMULÁTOR LETIŠTNÍHO RADARU
            Jan Havlíček
========================================

1 - Nová hra
2 - Ovládání
3 - Konec
Zadejte volbu:
```

- **1** – spustí novou hru,
- **2** – zobrazí nápovědu k ovládání,
- **3** – ukončí program.

## Průběh hry

Během hry je zobrazen radar (rámeček s mřížkou), stav paliva jednotlivých letadel
a výzva k zadání příkazu:

```
+------------------------+
|........................|
|........................|
|..1...#.............3...|
|......#.........###.....|
|......#.........###.....|
|...........PPP..........|
|...........PPP..........|
|...........PPP..........|
|...............######...|
|.....................2..|
|........................|
|........................|
+------------------------+

Letadlo 1: palivo 18
Letadlo 2: palivo 18
Letadlo 3: palivo 18
Příkaz: <číslo> <směr> ... (lze více najednou, např. "1 w 2 a"), k = konec
Zadejte příkaz:
```

## Symboly na radaru

| Symbol | Význam |
| ------ | ------ |
| `1`, `2`, `3` | letadla ve vzduchu (každé má vlastní barvu) |
| `P` | přistávací plocha |
| `#` | překážka (náraz = havárie) |
| `X` | srážka / náraz letadla |
| `.` | prázdný vzdušný prostor |

## Ovládání

Zadává se dvojice **číslo letadla** a **směr**. Na jeden řádek lze zadat i více
dvojic najednou – všechny se provedou v jednom tahu:

```
1 w          ... posun letadla 1 nahoru
2 a          ... posun letadla 2 vlevo
1 w 2 a 3 d  ... posun více letadel v jednom tahu
k            ... ukončení hry
```

Směry:

| Příkaz | Směr |
| ------ | ---- |
| `w` | nahoru |
| `s` | dolů |
| `a` | vlevo |
| `d` | vpravo |

Neplatný příkaz (špatné číslo, neznámý směr, pohyb mimo radar) program odmítne
a vyzve k zadání znovu – o chybu se nic nestane.

## Konec hry

Hra skončí výhrou (všechna letadla přistála) nebo neúspěchem (srážka, náraz do
překážky, dojití paliva). Poté se zobrazí souhrn:

```
--- Úspěch ---
Všechna letadla úspěšně přistála!

Přistálo letadel : 3 z 3
Odehráno tahů   : 25
Skóre tahu      : 356
Nejlepší skóre  : 356
```

- **Přistálo letadel** – kolik letadel úspěšně přistálo,
- **Odehráno tahů** – kolik tahů hráč odehrál,
- **Skóre tahu** – skóre tohoto spuštění,
- **Nejlepší skóre** – nejlepší skóre v rámci běhu programu.

Stisknutím libovolné klávesy se vrátíte zpět do hlavního menu.
