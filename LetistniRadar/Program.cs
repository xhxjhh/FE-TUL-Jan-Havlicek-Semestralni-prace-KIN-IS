namespace LetistniRadar
{
    /// <summary>
    /// Simulátor letištního radaru – semestrální projekt (konzolová aplikace v C#).
    ///
    /// ETAPA 1: Základní kostra aplikace a radarová mřížka.
    ///  - Úvodní obrazovka a hlavní menu.
    ///  - Ošetřený vstup od uživatele (TryParse + kontrola rozsahu).
    ///  - Opakované spuštění voleb bez nutnosti ukončit program.
    ///  - Vykreslení radarové mřížky (dvourozměrné pole) s rámečkem.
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
        /// Spustí novou hru a vykreslí radarovou mřížku s přistávací plochou
        /// a jedním statickým letadlem (pohyb bude doplněn později).
        /// </summary>
        private static void StartGame()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("--- Nová hra ---");
            Console.ResetColor();
            Console.WriteLine();

            // Vytvoření radarové mřížky a přidání jednoho letadla.
            char[,] radar = CreateRadar();
            radar[3, 5] = PlaneSymbol; // dočasně statické letadlo

            RenderRadar(radar);

            Pause();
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
        /// Vykreslí radarovou mřížku do konzole včetně rámečku
        /// a barevného odlišení jednotlivých prvků.
        /// </summary>
        /// <param name="radar">Radarová mřížka k vykreslení.</param>
        private static void RenderRadar(char[,] radar)
        {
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
                    char cell = radar[row, col];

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
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("(Pohyb letadel a pravidla doplníme v dalších částech.)");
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
