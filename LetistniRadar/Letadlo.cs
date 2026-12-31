namespace LetistniRadar
{
    /// <summary>
    /// Představuje jedno letadlo ve vzdušném prostoru.
    /// Uchovává svou polohu v radarové mřížce, palivo a stav přistání.
    /// </summary>
    internal class Letadlo
    {
        /// <summary>Pořadové číslo letadla (slouží hráči k výběru letadla).</summary>
        public int Cislo { get; }

        /// <summary>Řádek (svislá souřadnice) v radarové mřížce.</summary>
        public int Row { get; set; }

        /// <summary>Sloupec (vodorovná souřadnice) v radarové mřížce.</summary>
        public int Col { get; set; }

        /// <summary>
        /// Zbývající palivo letadla. Slouží jako časový limit –
        /// když palivo dojde, letadlo havaruje.
        /// </summary>
        public int Palivo { get; set; }

        /// <summary>Příznak, zda letadlo již bezpečně přistálo na ploše.</summary>
        public bool Pristalo { get; set; }

        /// <summary>
        /// Vytvoří letadlo na zadané pozici s daným množstvím paliva.
        /// </summary>
        /// <param name="cislo">Pořadové číslo letadla.</param>
        /// <param name="row">Počáteční řádek.</param>
        /// <param name="col">Počáteční sloupec.</param>
        /// <param name="palivo">Počáteční množství paliva.</param>
        public Letadlo(int cislo, int row, int col, int palivo)
        {
            Cislo = cislo;
            Row = row;
            Col = col;
            Palivo = palivo;
            Pristalo = false;
        }

        /// <summary>
        /// Posune letadlo o jeden krok daným směrem.
        /// </summary>
        /// <param name="deltaRow">Změna řádku (+1 dolů, -1 nahoru).</param>
        /// <param name="deltaCol">Změna sloupce (+1 vpravo, -1 vlevo).</param>
        public void Posun(int deltaRow, int deltaCol)
        {
            Row += deltaRow;
            Col += deltaCol;
        }
    }
}
