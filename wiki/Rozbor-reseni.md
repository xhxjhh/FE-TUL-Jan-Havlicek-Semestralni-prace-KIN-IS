# Rozbor řešení

## Použité technologie

- **Jazyk:** C# (.NET 10)
- **Typ aplikace:** konzolová aplikace (`OutputType: Exe`)
- **Prostředí:** textová konzole, barevné odlišení pomocí `Console.ForegroundColor`

## Struktura programu

Projekt se skládá ze dvou souborů:

| Soubor | Obsah |
| ------ | ----- |
| `Letadlo.cs` | Třída `Letadlo` – datová struktura jednoho letadla |
| `Program.cs` | Veškerá logika hry (menu, herní smyčka, vykreslování, vyhodnocení) |

### Třída `Letadlo`

Uchovává stav jednoho letadla:

- `Cislo` – pořadové číslo letadla (hráč jím letadlo vybírá),
- `Row`, `Col` – pozice v radarové mřížce,
- `Palivo` – zbývající palivo (časový limit),
- `Pristalo` – příznak, zda letadlo již bezpečně přistálo,
- metoda `Posun(deltaRow, deltaCol)` – posun letadla o jeden krok.

### Klíčové metody v `Program.cs`

| Metoda | Význam |
| ------ | ------ |
| `Main` | Hlavní smyčka – zobrazuje menu a spouští volby |
| `StartGame` | Herní smyčka jednoho spuštění hry |
| `CreateRadar` | Vytvoří mřížku, umístí přistávací plochu a překážky |
| `RenderRadar` | Vykreslí radar včetně letadel a rámečku |
| `ReadCommands` | Načte a ověří příkazy hráče |
| `MovePlane` | Posune letadlo a zkontroluje meze radaru |
| `IsOnLandingPad` | Zjistí, zda letadlo stojí na přistávací ploše |
| `JeKolize` | Detekce srážky dvou letadel |
| `JeNaraz` | Detekce nárazu do překážky |
| `VsechnaPristala` | Zjistí, zda už přistála všechna letadla |
| `ShowResult` | Zobrazí konečný stav a statistiky |
| `ShowHelp` | Nápověda k ovládání |
| `ColorFor` / `ColorLetadla` | Barvy jednotlivých prvků na radaru |

## Použité konstrukce jazyka

- **Dvourozměrné pole** `char[,]` pro radarovou mřížku
- **Kolekce** `List<Letadlo>` pro seznam letadel
- **Třída a objekt** (`Letadlo`, vlastnosti s `get`/`set`)
- **Ošetření vstupu** pomocí `int.TryParse` a kontroly rozsahu
- **Rozdělení vstupu** `string.Split` a **tuply** `(int cislo, char smer)`
- **Výstupní parametry** `out` (např. `JeKolize(..., out Letadlo? prvni, out Letadlo? druhe)`)
- **Nullable typy** (`Letadlo?`)
- **Výčtový typ** `ConsoleColor` pro barvy
- **Herní smyčka** `while` a **časový limit** (palivo jako čítač)

## Model času

Jeden řádek příkazů = **jeden tah** = jeden časový okamžik. V rámci tahu může
hráč zadat i více dvojic „číslo letadla + směr" (např. `1 w 2 a`) a všechny se
provedou současně. Po platném tahu se všem letadlům ve vzduchu sníží palivo o 1.

## Vývojový diagram

```mermaid
flowchart TD
    A([Start]) --> B[Zobraz hlavní menu]
    B --> C{Volba hráče}
    C -->|1| D[Nová hra]
    C -->|2| E[Nápověda - ovládání]
    C -->|3| Z([Konec])
    E --> B

    D --> F[Vytvoř radar, plochu a překážky]
    F --> G[Vytvoř letadla]
    G --> H[Vykresli radar a stav paliva]
    H --> I[Načti příkazy hráče]
    I --> J{Hráč ukončil hru?}
    J -->|ano| B
    J -->|ne| K[Proveď pohyby všech zadaných letadel]
    K --> L{Pohyb v pořádku?}
    L -->|ne - mimo radar / neplatné| H
    L -->|ano| M[Sníž palivo všem letadlům ve vzduchu]
    M --> N{Přistálo některé letadlo?}
    N -->|ano| N1[Označ jako přistálé]
    N -->|ne| O
    N1 --> O{Srážka letadel?}
    O -->|ano| P[Výsledek: srážka]
    O -->|ne| Q{Náraz do překážky?}
    Q -->|ano| R[Výsledek: náraz]
    Q -->|ne| S{Došlo někomu palivo?}
    S -->|ano| T[Výsledek: havárie]
    S -->|ne| U{Všechna letadla přistála?}
    U -->|ano| V[Výsledek: výhra]
    U -->|ne| H

    P --> W[Vypočti skóre a zobraz výsledek]
    R --> W
    T --> W
    V --> W
    W --> B
```

## Algoritmus jednoho tahu

1. Vykreslení radaru a stavu paliva.
2. Načtení příkazů (více dvojic na jednom řádku).
3. Provedení pohybů – kontrola, zda letadlo neopustí radar.
4. Snížení paliva všem letadlům ve vzduchu.
5. Vyhodnocení přistání (letadlo na ploše `P`).
6. Kontrola srážky, nárazu do překážky a dojití paliva.
7. Kontrola výhry (všechna letadla přistála), jinak pokračuj dalším tahem.
