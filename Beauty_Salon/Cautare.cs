using System;
using System.Data;

namespace Beauty_Salon
{
    // Filtrare comuna pentru toate tabelele din formulare:
    // pastreaza doar randurile in care cel putin o coloana contine textul cautat.
    public static class Cautare
    {
        public static DataTable Filtreaza(DataTable sursa, string text)
        {
            if (sursa == null)
            {
                return null;
            }

            text = (text ?? "").Trim();

            if (text == "")
            {
                return sursa;
            }

            DataTable rezultat = sursa.Clone();

            foreach (DataRow rand in sursa.Rows)
            {
                foreach (object valoare in rand.ItemArray)
                {
                    if (valoare == null || valoare == DBNull.Value)
                    {
                        continue;
                    }

                    if (valoare.ToString().IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        rezultat.ImportRow(rand);
                        break;
                    }
                }
            }

            return rezultat;
        }
    }
}
