namespace LetistniRadar
{
    /// <summary>
    /// Simulátor letištního radaru – semestrální projekt (konzolová aplikace v C#).
    ///
    /// ETAPA 1: Základní kostra aplikace a radarová mřížka.
    /// ETAPA 2: Ovládání letadla – zadávání příkazů a jeho pohyb po radaru.
    ///  - Úvodní obrazovka a hlavní menu.
    ///  - Ošetřený vstup od uživatele (TryParse + kontrola rozsahu).
    ///  - Opakované spuštění voleb bez nutnosti ukončit program.
    ///  - Vykreslení radarové mřížky (dvourozměrné pole) s rámečkem.
    ///  - Datová struktura letadla a jeho pohyb podle příkazů hráče.
    /// </summary>
    internal class Program
    {
        // Rozměry radarové mřížky: výška = počet řádků, šířka = počet sloupců.
        private const int RadarHeight = 20;
        private const int RadarWidth = 40;

        // Symbol prázdné buňky (volný vzdušný prostor).
        private const char EmptyCell = '.';

        // Symboly použité na radaru.
        private const char LandingPad = 'P';    // přistávací plocha
        private const char PlaneSymbol = 'A';   // letadlo ve vzduchu

        // Počáteční množství paliva – kolik tahů má letadlo k dispozici (časový limit).
        private const int StartFuel = 30;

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
            Console.ReadKey(true);
        }

        /// <summary>
        /// Vypíše úvodní obrazovku s názvem aplikace.
        /// </summary>
        private static void ShowTitle()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("      SIMULÁTOR LETIŠTNÍHO RADARU       ");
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
        /// Spustí novou hru. Hráč zadává příkazy a navádí letadlo
        /// po radarové mřížce. Každý pohyb spotřebuje palivo (časový limit).
        /// </summary>
        private static void StartGame()
        {
            // Základní mřížka obsahuje prázdné buňky a přistávací plochu.
            char[,] zaklad = CreateRadar();

            // Datová struktura letadla – zatím jedno letadlo s palivem.
            Letadlo letadlo = new Letadlo(3, 5, StartFuel);

            string zprava = "";
            string vysledek = "";
            bool uspech = false;
            bool hraBezi = true;

            // Hlavní herní smyčka – běží, dokud hráč nezadá 'k' nebo tah neskončí.
            while (hraBezi)
            {
                Console.Clear();
                RenderRadar(zaklad, letadlo);
                Console.WriteLine();

                // Zobrazení zbývajícího paliva (časový limit).
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"Zbývající palivo: {letadlo.Palivo}");
                Console.ResetColor();

                // Případná chybová zpráva z předchozího tahu.
                if (zprava.Length > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(zprava);
                    Console.ResetColor();
                }

                Console.WriteLine("Příkazy: w = nahoru, s = dolů, a = vlevo, d = vpravo, k = ukončit hru");

                char prikaz = ReadCommand();
                zprava = "";

                // Ukončení tahu hráčem.
                if (prikaz == 'k')
                {
                    hraBezi = false;
                    continue;
                }

                switch (prikaz)
                {
                    case 'w':
                        zprava = MovePlane(letadlo, -1, 0);
                        break;
                    case 's':
                        zprava = MovePlane(letadlo, 1, 0);
                        break;
                    case 'a':
                        zprava = MovePlane(letadlo, 0, -1);
                        break;
                    case 'd':
                        zprava = MovePlane(letadlo, 0, 1);
                        break;
                }

                // Úspěšný pohyb spotřebuje jedno palivo.
                if (zprava.Length == 0)
                {
                    letadlo.Palivo--;

                    // Nejdříve kontrolujeme přistání – i s posledním palivem je to výhra.
                    if (IsOnLandingPad(zaklad, letadlo))
                    {
                        vysledek = "Letadlo úspěšně přistálo!";
                        uspech = true;
                        hraBezi = false;
                    }
                    // Když palivo dojde, letadlo havaruje.
                    else if (letadlo.Palivo <= 0)
                    {
                        vysledek = "Došlo palivo! Letadlo havarovalo.";
                        hraBezi = false;
                    }
                }
            }

            // Pokud tah skončil, zobrazíme jeho výsledek.
            if (vysledek.Length > 0)
            {
                ShowResult(vysledek, uspech);
            }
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
        /// Zobrazí obrazovku s výsledkem tahu (úspěch / neúspěch).
        /// </summary>
        /// <param name="text">Text výsledku, který se hráči zobrazí.</param>
        /// <param name="uspech">True, pokud tah skončil úspěchem (přistáním).</param>
        private static void ShowResult(string text, bool uspech)
        {
            Console.Clear();
            Console.ForegroundColor = uspech ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(uspech ? "--- Úspěch ---" : "--- Neúspěch ---");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine(text);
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
        /// Načte a ověří příkaz od hráče. Vstup je ošetřen tak,
        /// aby program nespadl při neplatném zadání.
        /// </summary>
        /// <returns>Znak platného příkazu (w, a, s, d nebo k).</returns>
        private static char ReadCommand()
        {
            while (true)
            {
                Console.Write("Zadejte příkaz: ");
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    // Převedeme na malé písmeno, aby fungoval i uppercase vstup.
                    char prikaz = char.ToLower(input.Trim()[0]);

                    if (prikaz == 'w' || prikaz == 'a' || prikaz == 's' || prikaz == 'd' || prikaz == 'k')
                    {
                        return prikaz;
                    }
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Neplatný příkaz! Použijte w, a, s, d nebo k.");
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

            return radar;
        }

        /// <summary>
        /// Vykreslí radarovou mřížku včetně letadla, rámečku
        /// a barevného odlišení jednotlivých prvků.
        /// </summary>
        /// <param name="zaklad">Základní mřížka (prázdné buňky + přistávací plocha).</param>
        /// <param name="letadlo">Letadlo, které se má na radaru zobrazit.</param>
        private static void RenderRadar(char[,] zaklad, Letadlo letadlo)
        {
            // Kopie základní mřížky, do které se dokreslí letadlo.
            char[,] zobrazeni = (char[,])zaklad.Clone();
            zobrazeni[letadlo.Row, letadlo.Col] = PlaneSymbol;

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
        /// Vrátí barvu odpovídající danému symbolu na radaru.
        /// </summary>
        private static ConsoleColor ColorFor(char cell)
        {
            switch (cell)
            {
                case PlaneSymbol:
                    return ConsoleColor.Yellow;
                case LandingPad:
                    return ConsoleColor.Green;
                default:
                    return ConsoleColor.DarkGray;
            }
        }

        /// <summary>
        /// Zobrazí stručnou nápovědu k ovládání.
        /// </summary>
        private static void ShowHelp()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("--- Ovládání ---");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Radar zobrazuje letadla ve vzduchu.");
            Console.WriteLine("Cílem je navést letadla na přistávací plochu (P)");
            Console.WriteLine("dříve, než jim dojde palivo. Letadla se nesmí srazit.");
            Console.WriteLine();
            Console.WriteLine("Symboly na radaru:");
            Console.WriteLine("  A - letadlo ve vzduchu");
            Console.WriteLine("  P - přistávací plocha");
            Console.WriteLine("  . - prázdný vzdušný prostor");
            Console.WriteLine();
            Console.WriteLine("Příkazy při hře:");
            Console.WriteLine("  w / s / a / d - pohyb nahoru / dolů / vlevo / vpravo");
            Console.WriteLine("  k - ukončení hry");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("(Časový limit a pravidla doplníme v dalších částech.)");
            Console.ResetColor();
            Pause();
        }

        /// <summary>
        /// Pozastaví program a čeká na stisk libovolné klávesy.
        /// </summary>
        private static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Stiskněte libovolnou klávesu pro pokračování...");
            Console.ReadKey(true);
        }
    }
}
