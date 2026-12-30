namespace LetistniRadar
{
    /// <summary>
    /// Představuje jedno letadlo ve vzdušném prostoru.
    /// Uchovává svou polohu v radarové mřížce a umí se posunout o jeden krok.
    /// </summary>
    internal class Letadlo
    {
        /// <summary>Řádek (svislá souřadnice) v radarové mřížce.</summary>
        public int Row { get; set; }

        /// <summary>Sloupec (vodorovná souřadnice) v radarové mřížce.</summary>
        public int Col { get; set; }

        /// <summary>
        /// Vytvoří letadlo na zadané pozici.
        /// </summary>
        /// <param name="row">Počáteční řádek.</param>
        /// <param name="col">Počáteční sloupec.</param>
        public Letadlo(int row, int col)
        {
            Row = row;
            Col = col;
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
