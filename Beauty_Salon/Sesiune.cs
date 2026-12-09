using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Beauty_Salon
{
    // Utilizatorul conectat in aplicatie
    public static class Sesiune
    {
        public const string RolAdmin = "admin";
        public const string RolVizitator = "vizitator";

        public static string Utilizator { get; private set; } = "";
        public static string Rol { get; private set; } = RolVizitator;

        public static bool EsteAdmin
        {
            get { return Rol == RolAdmin; }
        }

        public static void ConecteazaVizitator()
        {
            Utilizator = "Vizitator";
            Rol = RolVizitator;
        }

        public static void Deconecteaza()
        {
            Utilizator = "";
            Rol = RolVizitator;
        }

        // Verifica utilizatorul si parola in tabelul Utilizator.
        // Returneaza true daca datele sunt corecte.
        public static bool Autentifica(string utilizator, string parola)
        {
            using (MySqlConnection conn = new Database().GetConnection())
            {
                conn.Open();

                string query = @"SELECT Rol FROM Utilizator
                                 WHERE Username = @user AND ParolaHash = @hash";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@user", utilizator);
                cmd.Parameters.AddWithValue("@hash", Hash(parola));

                object rol = cmd.ExecuteScalar();

                if (rol == null)
                {
                    return false;
                }

                Utilizator = utilizator;
                Rol = rol.ToString();

                return true;
            }
        }

        // Creeaza tabelul Utilizator daca nu exista, cu un cont implicit admin / admin123
        public static void PregatesteTabelUtilizatori()
        {
            using (MySqlConnection conn = new Database().GetConnection())
            {
                conn.Open();

                string creare = @"CREATE TABLE IF NOT EXISTS Utilizator (
                                    ID_Utilizator INT NOT NULL AUTO_INCREMENT,
                                    Username VARCHAR(50) NOT NULL,
                                    ParolaHash CHAR(64) NOT NULL,
                                    Rol VARCHAR(20) NOT NULL DEFAULT 'admin',
                                    PRIMARY KEY (ID_Utilizator),
                                    UNIQUE KEY (Username))";

                new MySqlCommand(creare, conn).ExecuteNonQuery();

                MySqlCommand numar = new MySqlCommand("SELECT COUNT(*) FROM Utilizator", conn);

                if (Convert.ToInt32(numar.ExecuteScalar()) == 0)
                {
                    MySqlCommand cmd = new MySqlCommand(
                        "INSERT INTO Utilizator (Username, ParolaHash, Rol) VALUES (@user, @hash, @rol)", conn);

                    cmd.Parameters.AddWithValue("@user", "admin");
                    cmd.Parameters.AddWithValue("@hash", Hash("admin123"));
                    cmd.Parameters.AddWithValue("@rol", RolAdmin);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Parolele nu se pastreaza in clar, ci ca hash SHA-256
        public static string Hash(string text)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] octeti = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
                StringBuilder sb = new StringBuilder();

                foreach (byte b in octeti)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }
        }
    }

    // Vizitatorul poate doar sa vada datele: ascundem butoanele de modificare
    // si blocam campurile de introducere.
    public static class Permisiuni
    {
        static readonly string[] butoaneAdmin = { "btnAdauga", "btnModifica", "btnSterge", "btnSalveaza", "btnAnuleaza" };

        public static void Aplica(Form form)
        {
            if (Sesiune.EsteAdmin)
            {
                return;
            }

            foreach (string nume in butoaneAdmin)
            {
                foreach (Control c in form.Controls.Find(nume, true))
                {
                    c.Visible = false;
                }
            }

            foreach (Control panou in form.Controls.Find("pnlDate", true))
            {
                foreach (Control c in panou.Controls)
                {
                    if (c is TextBox)
                    {
                        ((TextBox)c).ReadOnly = true;
                        c.BackColor = System.Drawing.Color.White;
                    }
                    else if (!(c is Label))
                    {
                        c.Enabled = false;
                    }
                }
            }

            foreach (Control c in form.Controls.Find("lblMod", true))
            {
                c.Visible = true;
            }

            // butonul "Curata" ramane, dar il mutam pe primul loc
            foreach (Control c in form.Controls.Find("btnCurata", true))
            {
                c.Left = 280;
                c.Text = "Golește";
            }
        }
    }
}
