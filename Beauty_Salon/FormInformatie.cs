using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Beauty_Salon
{
    // Pagina de setari: salonul are un singur rand de informatii,
    // care se incarca la deschidere si se modifica prin butonul Salveaza.
    public partial class FormInformatie : Form
    {
        Database db = new Database();

        // 0 = nu exista inca informatii in baza de date (la salvare se face INSERT)
        int idInformatie = 0;

        public FormInformatie()
        {
            InitializeComponent();
        }

        private void FormInformatie_Load(object sender, EventArgs e)
        {
            IncarcaInformatii();
        }

        private void IncarcaInformatii()
        {
            // valori implicite, daca tabelul este gol
            idInformatie = 0;

            txtDenumire.Text = "";
            txtAdresa.Text = "";
            txtTelefon.Text = "";
            txtEmail.Text = "";
            txtDescriere.Text = "";

            dtpOraDeschidere.Value = DateTime.Today.AddHours(9);
            dtpOraInchidere.Value = DateTime.Today.AddHours(20);

            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM InformatieSalon ORDER BY ID_Informatie LIMIT 1";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            idInformatie = Convert.ToInt32(reader["ID_Informatie"]);

                            txtDenumire.Text = reader["DenumireSalon"].ToString();
                            txtAdresa.Text = reader["Adresa"].ToString();
                            txtTelefon.Text = reader["Telefon"].ToString();
                            txtEmail.Text = reader["Email"].ToString();
                            txtDescriere.Text = reader["Descriere"].ToString();

                            dtpOraDeschidere.Value = DateTime.Today.Add((TimeSpan)reader["OraDeschidere"]);
                            dtpOraInchidere.Value = DateTime.Today.Add((TimeSpan)reader["OraInchidere"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message);
            }
        }

        private TimeSpan Ora(DateTimePicker dtp)
        {
            return new TimeSpan(dtp.Value.Hour, dtp.Value.Minute, 0);
        }

        private bool ValideazaDate()
        {
            string errors = "";

            string denumire = txtDenumire.Text.Trim();
            string adresa = txtAdresa.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string email = txtEmail.Text.Trim();

            // Validare denumire
            if (denumire.Length < 2)
            {
                errors += "Denumirea salonului trebuie sa contina minimum 2 caractere!\n";
            }

            // Validare adresa
            if (adresa.Length < 5)
            {
                errors += "Adresa trebuie sa contina minimum 5 caractere!\n";
            }

            // Validare telefon
            int nrCifre = 0;

            if (telefon == "")
            {
                errors += "Telefonul este obligatoriu!\n";
            }
            else
            {
                for (int i = 0; i < telefon.Length; i++)
                {
                    if (Char.IsDigit(telefon[i]))
                    {
                        nrCifre++;
                    }
                    else if (telefon[i] != '+' && telefon[i] != ' ' &&
                             telefon[i] != '-' && telefon[i] != '(' &&
                             telefon[i] != ')')
                    {
                        errors += "Telefonul contine caractere nepermise!\n";
                        break;
                    }
                }

                if (nrCifre < 7 || nrCifre > 15)
                {
                    errors += "Telefonul trebuie sa contina intre 7 si 15 cifre!\n";
                }
            }

            // Validare email (optional in baza de date)
            if (email != "")
            {
                try
                {
                    MailAddress verificare = new MailAddress(email);

                    if (verificare.Address != email)
                    {
                        errors += "Emailul nu este valid!\n";
                    }
                }
                catch
                {
                    errors += "Emailul nu este valid!\n";
                }
            }

            // Validare program
            if (Ora(dtpOraDeschidere) >= Ora(dtpOraInchidere))
            {
                errors += "Ora deschiderii trebuie sa fie inaintea orei inchiderii!\n";
            }

            if (errors != "")
            {
                MessageBox.Show(
                    errors,
                    "Atentie!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }

            return true;
        }

        private object EmailSauNull()
        {
            string email = txtEmail.Text.Trim();

            if (email == "")
            {
                return DBNull.Value;
            }

            return email;
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            if (!ValideazaDate())
            {
                return;
            }

            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query;

                    if (idInformatie == 0)
                    {
                        // prima salvare: tabelul era gol
                        query = @"INSERT INTO InformatieSalon
                            (DenumireSalon, Adresa, Telefon, Email,
                             OraDeschidere, OraInchidere, Descriere)
                            VALUES
                            (@denumire, @adresa, @telefon, @email,
                             @deschidere, @inchidere, @descriere)";
                    }
                    else
                    {
                        query = @"UPDATE InformatieSalon
                             SET DenumireSalon = @denumire,
                                 Adresa = @adresa,
                                 Telefon = @telefon,
                                 Email = @email,
                                 OraDeschidere = @deschidere,
                                 OraInchidere = @inchidere,
                                 Descriere = @descriere
                             WHERE ID_Informatie = @id";
                    }

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@denumire", txtDenumire.Text.Trim());
                    cmd.Parameters.AddWithValue("@adresa", txtAdresa.Text.Trim());
                    cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", EmailSauNull());
                    cmd.Parameters.AddWithValue("@deschidere", Ora(dtpOraDeschidere));
                    cmd.Parameters.AddWithValue("@inchidere", Ora(dtpOraInchidere));
                    cmd.Parameters.AddWithValue("@descriere", txtDescriere.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", idInformatie);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Informatiile salonului au fost salvate cu succes!");

                    IncarcaInformatii();
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Eroare MySQL: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message);
            }
        }

        // Renunta la modificari si reincarca datele din baza de date
        private void btnAnuleaza_Click(object sender, EventArgs e)
        {
            IncarcaInformatii();
        }
    }
}
