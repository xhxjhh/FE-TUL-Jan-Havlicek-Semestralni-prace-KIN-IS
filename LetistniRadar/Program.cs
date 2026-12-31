namespace LetistniRadar
{
    /// <summary>
    /// Simulátor letištního radaru – semestrální projekt (konzolová aplikace v C#).
    ///
    /// ETAPA 1: Základní kostra aplikace a radarová mřížka.
    /// ETAPA 2: Ovládání letadla – zadávání příkazů a jeho pohyb po radaru.
    /// ETAPA 3: Více letadel, detekce srážek a skóre.
    /// ETAPA 4: Více příkazů v jednom tahu a překážky v prostoru.
    ///  - Úvodní obrazovka a hlavní menu.
    ///  - Ošetřený vstup od uživatele (TryParse + kontrola rozsahu).
    ///  - Opakované spuštění voleb bez nutnosti ukončit program.
    ///  - Vykreslení radarové mřížky (dvourozměrné pole) s rámečkem.
    ///  - Datová struktura letadla a jeho pohyb podle příkazů hráče.
    /// </summary>
    internal class Program
    {
        // Rozměry radarové mřížky: výška = počet řádků, šířka = počet sloupců.
        private const int RadarHeight = 12;
        private const int RadarWidth = 24;

        // Symbol prázdné buňky (volný vzdušný prostor).
        private const char EmptyCell = '.';

        // Symboly použité na radaru.
        // Každé letadlo se zobrazuje svým pořadovým číslem (1, 2, 3) – viz SymbolLetadla.
        private const char LandingPad = 'P';     // přistávací plocha
        private const char CollisionSymbol = 'X'; // srážka / náraz
        private const char Obstacle = '#';       // překážka (náraz = havárie)

        // Počáteční množství paliva – kolik tahů má letadlo k dispozici (časový limit).
        // Nastaveno úměrně k menšímu radaru, aby hra nebyla zbytečně dlouhá.
        private const int StartFuel = 18;

        // Nejlepší dosažené skóre v rámci jednoho spuštění programu (statistika).
        private static int nejlepsiSkore = 0;

        /// <summary>
        /// Vstupní bod programu. Obsahuje hlavní smyčku, která umožňuje
        /// opakované spuštění voleb bez ukončení aplikace.
        /// </summary>
        static void Main(string[] args)
        {
            // Nastavení kódování kvůli správnému zobrazení textu v konzoli.
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            bool running = true;
            while (running)
            {
                ShowTitle();
                int choice = ReadMenuChoice();

                switch (choice)
                {
                    case 1:
                        StartGame();
                        break;
                    case 2:
                        ShowHelp();
                        break;
                    case 3:
                        running = false;
                        break;
                }
            }

            Console.WriteLine();
            Console.WriteLine("Děkuji za hru. Stiskněte libovolnou klávesu pro ukončení...");
            SafeReadKey();
        }

        /// <summary>
        /// Vypíše úvodní obrazovku s názvem aplikace.
        /// </summary>
        private static void ShowTitle()
        {
            SafeClear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("      SIMULÁTOR LETIŠTNÍHO RADARU       ");
            Console.WriteLine("            Jan Havlíček                ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();
        }

        /// <summary>
        /// Nabídne hlavní menu a načte volbu od uživatele.
        /// Vstup je ošetřen tak, aby program nespadl při chybném zadání.
        /// </summary>
        /// <returns>Zvolené číslo 1 až 3.</returns>
        private static int ReadMenuChoice()
        {
            while (true)
            {
                Console.WriteLine("1 - Nová hra");
                Console.WriteLine("2 - Ovládání");
                Console.WriteLine("3 - Konec");
                Console.Write("Zadejte volbu: ");

                string? input = Console.ReadLine();

                // TryParse zajistí, že při nečíselném vstupu program nespadne.
                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 3)
                {
                    return choice;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Neplatná volba! Zadejte prosím číslo 1 až 3.");
                Console.ResetColor();
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Spustí novou hru. Hráč navádí více letadel po radarové mřížce.
        /// V každém tahu navede jedno letadlo; všem letadlům ve vzduchu
        /// přitom ubývá palivo (časový limit).
        /// </summary>
        private static void StartGame()
        {
            // Základní mřížka obsahuje prázdné buňky a přistávací plochu.
            char[,] zaklad = CreateRadar();

            // Seznam letadel na různých startovních pozicích.
            // Pozice odpovídají menší mřížce 12x24 (řádky 0-11, sloupce 0-23)
            // a neleží na překážkách ani na přistávací ploše.
            List<Letadlo> letadla = new List<Letadlo>
            {
                new Letadlo(1, 2, 2, StartFuel),
                new Letadlo(2, 9, 21, StartFuel),
                new Letadlo(3, 2, 20, StartFuel)
            };

            string zprava = "";
            string vysledek = "";
            bool uspech = false;
            bool hraBezi = true;
            int tahy = 0;

            // Hlavní herní smyčka – běží, dokud hráč nezadá 'k' nebo hra neskončí.
            while (hraBezi)
            {
                SafeClear();
                RenderRadar(zaklad, letadla);
                Console.WriteLine();

                // Zobrazení stavu jednotlivých letadel (palivo).
                // Barva textu odpovídá barvě daného letadla na radaru.
                foreach (Letadlo l in letadla)
                {
                    Console.ForegroundColor = ColorLetadla(l.Cislo);
                    Console.WriteLine(l.Pristalo
                        ? $"Letadlo {l.Cislo}: přistálo"
                        : $"Letadlo {l.Cislo}: palivo {l.Palivo}");
                }
                Console.ResetColor();

                // Případná chybová zpráva z předchozího tahu.
                if (zprava.Length > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(zprava);
                    Console.ResetColor();
                }

                Console.WriteLine("Příkaz: <číslo> <směr> ... (lze více najednou, např. \"1 w 2 a\"), k = konec");

                List<(int cislo, char smer)> prikazy = ReadCommands(letadla.Count);
                zprava = "";

                // Prázdný seznam = ukončení hry hráčem.
                if (prikazy.Count == 0)
                {
                    hraBezi = false;
                    continue;
                }

                // Provedení všech zadaných pohybů – patří do jednoho tahu.
                bool chybaTahu = false;
                foreach ((int cislo, char smer) in prikazy)
                {
                    Letadlo? vybrane = NajdiLetadlo(letadla, cislo);
                    if (vybrane == null || vybrane.Pristalo)
                    {
                        zprava = $"Letadlo {cislo} nelze navádět.";
                        chybaTahu = true;
                        break;
                    }

                    switch (smer)
                    {
                        case 'w':
                            zprava = MovePlane(vybrane, -1, 0);
                            break;
                        case 's':
                            zprava = MovePlane(vybrane, 1, 0);
                            break;
                        case 'a':
                            zprava = MovePlane(vybrane, 0, -1);
                            break;
                        case 'd':
                            zprava = MovePlane(vybrane, 0, 1);
                            break;
                    }

                    // Neplatný pohyb (mimo radar) – tah se nepočítá.
                    if (zprava.Length > 0)
                    {
                        chybaTahu = true;
                        break;
                    }
                }

                if (chybaTahu)
                {
                    continue;
                }

                // Čas plyne – všem letadlům ve vzduchu ubývá palivo.
                // Platný pohyb se počítá jako odehraný tah.
                tahy++;
                foreach (Letadlo l in letadla)
                {
                    if (!l.Pristalo)
                    {
                        l.Palivo--;
                    }
                }

                // Vyhodnocení přistání jednotlivých letadel.
                foreach (Letadlo l in letadla)
                {
                    if (!l.Pristalo && IsOnLandingPad(zaklad, l))
                    {
                        l.Pristalo = true;
                    }
                }

                // Detekce srážky dvou letadel, která jsou stále ve vzduchu.
                if (JeKolize(letadla, out Letadlo? prvni, out Letadlo? druhe))
                {
                    vysledek = $"Srážka! Letadla {prvni!.Cislo} a {druhe!.Cislo} se srazila.";
                    hraBezi = false;
                    continue;
                }

                // Detekce nárazu do překážky.
                if (JeNaraz(zaklad, letadla, out Letadlo? vinnik))
                {
                    vysledek = $"Letadlo {vinnik!.Cislo} narazilo do překážky!";
                    hraBezi = false;
                    continue;
                }

                // Havárie – některému letadlu došlo palivo.
                foreach (Letadlo l in letadla)
                {
                    if (!l.Pristalo && l.Palivo <= 0)
                    {
                        vysledek = $"Letadlu {l.Cislo} došlo palivo a havarovalo!";
                        hraBezi = false;
                        break;
                    }
                }

                if (!hraBezi)
                {
                    continue;
                }

                // Výhra – všechna letadla bezpečně přistála.
                if (VsechnaPristala(letadla))
                {
                    vysledek = "Všechna letadla úspěšně přistála!";
                    uspech = true;
                    hraBezi = false;
                }
            }

            // Pokud hra skončila, spočítáme statistiky a zobrazíme poslední stav.
            if (vysledek.Length > 0)
            {
                // Počet úspěšně přistálých letadel a jejich zbývající palivo.
                int pristala = 0;
                int zbylePalivo = 0;
                foreach (Letadlo l in letadla)
                {
                    if (l.Pristalo)
                    {
                        pristala++;
                        zbylePalivo += l.Palivo;
                    }
                }

                // Skóre: 100 bodů za každé přistálé letadlo
                // + 2 body za každou ušetřenou jednotku paliva.
                int skore = pristala * 100 + zbylePalivo * 2;
                if (skore > nejlepsiSkore)
                {
                    nejlepsiSkore = skore;
                }

                string souhrn =
                    $"Přistálo letadel : {pristala} z {letadla.Count}\n" +
                    $"Odehráno tahů   : {tahy}\n" +
                    $"Skóre tahu      : {skore}\n" +
                    $"Nejlepší skóre  : {nejlepsiSkore}";

                ShowResult(zaklad, letadla, vysledek, uspech, souhrn);
            }
        }

        /// <summary>
        /// Vyhledá letadlo podle jeho čísla.
        /// </summary>
        /// <param name="letadla">Seznam letadel.</param>
        /// <param name="cislo">Hledané číslo letadla.</param>
        /// <returns>Nalezené letadlo, nebo null.</returns>
        private static Letadlo? NajdiLetadlo(List<Letadlo> letadla, int cislo)
        {
            foreach (Letadlo l in letadla)
            {
                if (l.Cislo == cislo)
                {
                    return l;
                }
            }
            return null;
        }

        /// <summary>
        /// Zjistí, zda všechna letadla již bezpečně přistála.
        /// </summary>
        /// <param name="letadla">Seznam letadel.</param>
        /// <returns>True, pokud přistála všechna letadla.</returns>
        private static bool VsechnaPristala(List<Letadlo> letadla)
        {
            foreach (Letadlo l in letadla)
            {
                if (!l.Pristalo)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Zjistí, zda se dvě letadla ve vzduchu nacházejí na stejné buňce.
        /// </summary>
        /// <param name="letadla">Seznam letadel.</param>
        /// <param name="prvni">První letadlo účastnící se srážky.</param>
        /// <param name="druhe">Druhé letadlo účastnící se srážky.</param>
        /// <returns>True, pokud došlo ke srážce.</returns>
        private static bool JeKolize(List<Letadlo> letadla, out Letadlo? prvni, out Letadlo? druhe)
        {
            prvni = null;
            druhe = null;

            for (int i = 0; i < letadla.Count; i++)
            {
                if (letadla[i].Pristalo)
                {
                    continue;
                }

                for (int j = i + 1; j < letadla.Count; j++)
                {
                    if (letadla[j].Pristalo)
                    {
                        continue;
                    }

                    // Srážka nastane, když dvě letadla ve vzduchu sdílejí stejnou buňku.
                    if (letadla[i].Row == letadla[j].Row && letadla[i].Col == letadla[j].Col)
                    {
                        prvni = letadla[i];
                        druhe = letadla[j];
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Zjistí, zda některé letadlo ve vzduchu narazilo do překážky.
        /// </summary>
        /// <param name="zaklad">Základní mřížka s překážkami.</param>
        /// <param name="letadla">Seznam letadel.</param>
        /// <param name="vinnik">Letadlo, které do překážky narazilo.</param>
        /// <returns>True, pokud došlo k nárazu.</returns>
        private static bool JeNaraz(char[,] zaklad, List<Letadlo> letadla, out Letadlo? vinnik)
        {
            vinnik = null;

            foreach (Letadlo l in letadla)
            {
                if (!l.Pristalo && zaklad[l.Row, l.Col] == Obstacle)
                {
                    vinnik = l;
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Zjistí, zda letadlo stojí na přistávací ploše.
        /// </summary>
        /// <param name="zaklad">Základní mřížka s přistávací plochou.</param>
        /// <param name="letadlo">Letadlo, jehož pozice se kontroluje.</param>
        /// <returns>True, pokud letadlo stojí na přistávací ploše.</returns>
        private static bool IsOnLandingPad(char[,] zaklad, Letadlo letadlo)
        {
            return zaklad[letadlo.Row, letadlo.Col] == LandingPad;
        }

        /// <summary>
        /// Zobrazí poslední stav radaru, výsledek tahu a souhrnné statistiky.
        /// </summary>
        /// <param name="zaklad">Základní mřížka radaru.</param>
        /// <param name="letadla">Seznam letadel pro závěrečné vykreslení.</param>
        /// <param name="text">Text výsledku, který se hráči zobrazí.</param>
        /// <param name="uspech">True, pokud tah skončil úspěchem (přistáním).</param>
        /// <param name="souhrn">Souhrnné statistiky odehrané hry.</param>
        private static void ShowResult(char[,] zaklad, List<Letadlo> letadla, string text, bool uspech, string souhrn)
        {
            SafeClear();
            RenderRadar(zaklad, letadla);
            Console.WriteLine();
            Console.ForegroundColor = uspech ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(uspech ? "--- Úspěch ---" : "--- Neúspěch ---");
            Console.ResetColor();
            Console.WriteLine(text);
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(souhrn);
            Console.ResetColor();
            Pause();
        }

        /// <summary>
        /// Posune letadlo o jeden krok daným směrem. Pokud by letadlo
        /// vyletělo mimo radar, pohyb neprovede a vrátí chybovou zprávu.
        /// </summary>
        /// <returns>Prázdný řetězec při úspěchu, jinak chybová zpráva.</returns>
        private static string MovePlane(Letadlo letadlo, int deltaRow, int deltaCol)
        {
            int newRow = letadlo.Row + deltaRow;
            int newCol = letadlo.Col + deltaCol;

            // Kontrola, zda nová pozice zůstává v prostoru radaru.
            if (newRow < 0 || newRow >= RadarHeight || newCol < 0 || newCol >= RadarWidth)
            {
                return "Letadlo nemůže opustit prostor radaru!";
            }

            letadlo.Posun(deltaRow, deltaCol);
            return "";
        }

        /// <summary>
        /// Načte a ověří příkazy od hráče. Na jednom řádku lze zadat více
        /// dvojic "číslo směr" (např. "1 w 2 a"), které se provedou v jednom tahu.
        /// Vstup je ošetřen tak, aby program nespadl při neplatném zadání.
        /// </summary>
        /// <param name="pocetLetadel">Počet letadel (mez pro číslo letadla).</param>
        /// <returns>
        /// Seznam dvojic (číslo letadla, směr). Prázdný seznam znamená ukončení hry.
        /// </returns>
        private static List<(int cislo, char smer)> ReadCommands(int pocetLetadel)
        {
            while (true)
            {
                Console.Write("Zadejte příkaz: ");
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    string text = input.Trim();

                    // Samotné "k" ukončí hru (prázdný seznam).
                    if (char.ToLower(text[0]) == 'k')
                    {
                        return new List<(int cislo, char smer)>();
                    }

                    // Rozdělení na jednotlivé části (dvojice číslo + směr).
                    string[] casti = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    // Musí jít o sudý počet částí: (číslo, směr) (číslo, směr) ...
                    if (casti.Length > 0 && casti.Length % 2 == 0)
                    {
                        var prikazy = new List<(int cislo, char smer)>();
                        bool vsechnyPlatne = true;

                        for (int i = 0; i < casti.Length; i += 2)
                        {
                            // TryParse zajistí, že nečíselné zadání program neshodí.
                            if (int.TryParse(casti[i], out int cislo) && cislo >= 1 && cislo <= pocetLetadel)
                            {
                                char smer = char.ToLower(casti[i + 1][0]);

                                if (smer == 'w' || smer == 'a' || smer == 's' || smer == 'd')
                                {
                                    prikazy.Add((cislo, smer));
                                    continue;
                                }
                            }

                            vsechnyPlatne = false;
                            break;
                        }

                        if (vsechnyPlatne)
                        {
                            return prikazy;
                        }
                    }
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Neplatný příkaz! Zadejte dvojice \"číslo směr\", např. \"1 w 2 a\" " +
                                  $"(číslo 1-{pocetLetadel}, směr w/a/s/d) nebo k.");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Vytvoří radarovou mřížku (dvourozměrné pole), vyplní ji prázdnými
        /// buňkami a doprostřed umístí přistávací plochu.
        /// </summary>
        /// <returns>Inicializované dvourozměrné pole znaků.</returns>
        private static char[,] CreateRadar()
        {
            char[,] radar = new char[RadarHeight, RadarWidth];

            // Vyplnění celého pole prázdnými buňkami.
            for (int row = 0; row < RadarHeight; row++)
            {
                for (int col = 0; col < RadarWidth; col++)
                {
                    radar[row, col] = EmptyCell;
                }
            }

            // Přistávací plocha 3x3 umístěná do středu radaru.
            int centerRow = RadarHeight / 2;
            int centerCol = RadarWidth / 2;

            for (int row = centerRow - 1; row <= centerRow + 1; row++)
            {
                for (int col = centerCol - 1; col <= centerCol + 1; col++)
                {
                    radar[row, col] = LandingPad;
                }
            }

            // Překážky v prostoru – do nich letadlo nesmí vletět (náraz = havárie).
            // Pozice jsou zvolené vzhledem k menší mřížce tak, aby vždy
            // zůstala volná cesta k přistávací ploše.
            // Svislá stěna (vlevo od plochy).
            for (int row = 2; row <= 4; row++)
            {
                radar[row, 6] = Obstacle;
            }

            // Vodorovná stěna (vpravo dole).
            for (int col = 15; col <= 20; col++)
            {
                radar[8, col] = Obstacle;
            }

            // Menší blok překážek (vpravo nahoře).
            for (int row = 3; row <= 4; row++)
            {
                for (int col = 16; col <= 18; col++)
                {
                    radar[row, col] = Obstacle;
                }
            }

            return radar;
        }

        /// <summary>
        /// Vykreslí radarovou mřížku včetně všech letadel, rámečku
        /// a barevného odlišení jednotlivých prvků.
        /// </summary>
        /// <param name="zaklad">Základní mřížka (prázdné buňky + přistávací plocha).</param>
        /// <param name="letadla">Seznam letadel, která se mají na radaru zobrazit.</param>
        private static void RenderRadar(char[,] zaklad, List<Letadlo> letadla)
        {
            // Kopie základní mřížky, do které se dokreslí letadla ve vzduchu.
            char[,] zobrazeni = (char[,])zaklad.Clone();

            foreach (Letadlo l in letadla)
            {
                // Přistálá letadla se již na radaru nezobrazují.
                if (!l.Pristalo)
                {
                    char stavajici = zobrazeni[l.Row, l.Col];

                    // Srážka dvou letadel nebo náraz do překážky = symbol X.
                    if (JeSymbolLetadla(stavajici) || stavajici == Obstacle)
                    {
                        zobrazeni[l.Row, l.Col] = CollisionSymbol;
                    }
                    else
                    {
                        // Každé letadlo má na radaru své číslo, hráč je snadno rozezná.
                        zobrazeni[l.Row, l.Col] = SymbolLetadla(l.Cislo);
                    }
                }
            }

            // Horní okraj rámečku.
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("+");
            for (int col = 0; col < RadarWidth; col++)
            {
                Console.Write("-");
            }
            Console.WriteLine("+");

            // Jednotlivé řádky radaru.
            for (int row = 0; row < RadarHeight; row++)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("|");

                for (int col = 0; col < RadarWidth; col++)
                {
                    char cell = zobrazeni[row, col];

                    // Každý typ prvku má vlastní barvu.
                    Console.ForegroundColor = ColorFor(cell);
                    Console.Write(cell);
                }

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("|");
            }

            // Dolní okraj rámečku.
            Console.Write("+");
            for (int col = 0; col < RadarWidth; col++)
            {
                Console.Write("-");
            }
            Console.WriteLine("+");
            Console.ResetColor();
        }

        /// <summary>
        /// Vrátí symbol, kterým se letadlo zobrazuje na radaru (jeho pořadové číslo).
        /// </summary>
        /// <param name="cislo">Pořadové číslo letadla.</param>
        /// <returns>Znak s číslem letadla (např. '1').</returns>
        private static char SymbolLetadla(int cislo)
        {
            return (char)('0' + cislo);
        }

        /// <summary>
        /// Zjistí, zda daný znak představuje letadlo (číslice 1-9).
        /// </summary>
        /// <param name="cell">Znak buňky na radaru.</param>
        /// <returns>True, pokud jde o symbol letadla.</returns>
        private static bool JeSymbolLetadla(char cell)
        {
            return cell >= '1' && cell <= '9';
        }

        /// <summary>
        /// Vrátí barvu, kterou se dané letadlo zobrazuje (na radaru i ve výpisu stavu).
        /// Každé letadlo má vlastní barvu, aby se dalo snadno rozeznat.
        /// </summary>
        /// <param name="cislo">Pořadové číslo letadla.</param>
        /// <returns>Barva přiřazená letadlu.</returns>
        private static ConsoleColor ColorLetadla(int cislo)
        {
            switch (cislo)
            {
                case 1:
                    return ConsoleColor.Yellow;
                case 2:
                    return ConsoleColor.Cyan;
                case 3:
                    return ConsoleColor.Magenta;
                default:
                    return ConsoleColor.Yellow;
            }
        }

        /// <summary>
        /// Vrátí barvu odpovídající danému symbolu na radaru.
        /// </summary>
        private static ConsoleColor ColorFor(char cell)
        {
            // Číslice představují letadla – barva se odvíjí od jejich čísla.
            if (JeSymbolLetadla(cell))
            {
                return ColorLetadla(cell - '0');
            }

            switch (cell)
            {
                case LandingPad:
                    return ConsoleColor.Green;
                case Obstacle:
                    return ConsoleColor.DarkRed;
                case CollisionSymbol:
                    return ConsoleColor.Red;
                default:
                    return ConsoleColor.DarkGray;
            }
        }

        /// <summary>
        /// Zobrazí stručnou nápovědu k ovládání.
        /// </summary>
        private static void ShowHelp()
        {
            SafeClear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("--- Ovládání ---");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Radar zobrazuje letadla ve vzduchu.");
            Console.WriteLine("Cílem je navést letadla na přistávací plochu (P)");
            Console.WriteLine("dříve, než jim dojde palivo. Letadla se nesmí srazit");
            Console.WriteLine("ani vletět do překážky.");
            Console.WriteLine();
            Console.WriteLine("Symboly na radaru:");
            Console.WriteLine("  1, 2, 3 - letadla ve vzduchu (každé má vlastní barvu)");
            Console.WriteLine("  P - přistávací plocha");
            Console.WriteLine("  # - překážka (náraz = havárie)");
            Console.WriteLine("  X - srážka / náraz letadla");
            Console.WriteLine("  . - prázdný vzdušný prostor");
            Console.WriteLine();
            Console.WriteLine("Příkazy při hře:");
            Console.WriteLine("  <číslo> <směr> - navedení letadla, např. \"1 w\"");
            Console.WriteLine("  Lze zadat více příkazů najednou, např. \"1 w 2 a\"");
            Console.WriteLine("  směry: w = nahoru, s = dolů, a = vlevo, d = vpravo");
            Console.WriteLine("  k - ukončení hry");
            Console.WriteLine();
            Console.WriteLine("Jeden řádek příkazů = jeden časový okamžik (tah) –");
            Console.WriteLine("všem letadlům ve vzduchu při něm ubývá palivo.");
            Console.WriteLine();
            Console.WriteLine("Do překážek (#) letadla nesmí vletět – náraz znamená havárii.");
            Pause();
        }

        /// <summary>
        /// Vymaže obrazovku. Pokud není připojena konzole (např. přesměrovaný
        /// výstup), vymazání se přeskočí a program nespadne.
        /// </summary>
        private static void SafeClear()
        {
            try
            {
                Console.Clear();
            }
            catch (System.IO.IOException)
            {
                // Bez připojené konzole není co mazat.
            }
        }

        /// <summary>
        /// Čeká na stisk klávesy. Pokud není možné klávesu načíst
        /// (přesměrovaný vstup), čekání se přeskočí a program nespadne.
        /// </summary>
        private static void SafeReadKey()
        {
            try
            {
                Console.ReadKey(true);
            }
            catch (System.InvalidOperationException)
            {
                // Bez interaktivní konzole nelze klávesu načíst.
            }
        }

        /// <summary>
        /// Pozastaví program a čeká na stisk libovolné klávesy.
        /// </summary>
        private static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Stiskněte libovolnou klávesu pro pokračování...");
            SafeReadKey();
        }
    }
}
