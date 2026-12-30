namespace LetistniRadar
{
    /// <summary>
    /// Simulátor letištního radaru – semestrální projekt (konzolová aplikace v C#).
    ///
    /// ETAPA 1 / COMMIT 1: Základní kostra aplikace.
    ///  - Úvodní obrazovka a hlavní menu.
    ///  - Ošetřený vstup od uživatele (TryParse + kontrola rozsahu).
    ///  - Opakované spuštění voleb bez nutnosti ukončit program.
    /// </summary>
    internal class Program
    {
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
        /// Spustí novou hru.
        /// Zatím obsahuje pouze přípravu – radarová mřížka bude doplněna
        /// v navazujícím commitu.
        /// </summary>
        private static void StartGame()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("--- Nová hra ---");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Příprava hry...");
            Console.WriteLine("Radarová mřížka bude doplněna v další části.");
            Pause();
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
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("(Symboly a podrobná pravidla doplníme v dalších částech.)");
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
