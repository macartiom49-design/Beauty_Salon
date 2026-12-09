using MySql.Data.MySqlClient;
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



namespace Beauty_Salon
{

    public partial class FormClient : Form
    {
        Database db = new Database();

        int idClientSelectat = 0;

        // tabelul complet incarcat din baza de date (folosit la cautare)
        DataTable tabelClienti;
        public FormClient()
        {
            InitializeComponent();
        }
        private void AfiseazaClienti()
        {
            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM Client_";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);

                    DataTable tabel = new DataTable();

                    adapter.Fill(tabel);

                    tabelClienti = tabel;

                    AplicaFiltru();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message);
            }
        }

        private void AplicaFiltru()
        {
            dgvClienti.DataSource = Cautare.Filtreaza(tabelClienti, txtCauta.Text);
        }

        private void txtCauta_TextChanged(object sender, EventArgs e)
        {
            AplicaFiltru();
        }

        private bool ValideazaDate()
        {
            string errors = "";

            string nume = txtNume.Text.Trim();
            string prenume = txtPrenume.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string email = txtEmail.Text.Trim();

            // Validare nume
            if (nume.Length < 2)
            {
                errors += "Numele trebuie sa contina minimum 2 caractere!\n";
            }

            // Validare prenume
            if (prenume.Length < 2)
            {
                errors += "Prenumele trebuie sa contina minimum 2 caractere!\n";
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

            // Validare email
            if (email == "")
            {
                errors += "Emailul este obligatoriu!\n";
            }
            else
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
        private void FormClient_Load(object sender, EventArgs e)
        {
            AfiseazaClienti();

            dgvClienti.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClienti.MultiSelect = false;
            dgvClienti.ReadOnly = true;
            dgvClienti.AllowUserToAddRows = false;
        }

        private void btnCurata_Click(object sender, EventArgs e)
        {
            txtNume.Text = "";
            txtTelefon.Text = "";
            txtEmail.Text = "";
            txtPrenume.Text = "";

            idClientSelectat = 0;

            dgvClienti.ClearSelection();

            txtNume.Focus();
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            // Verificam datele introduse
            if (!ValideazaDate())
            {
                return;
            }

            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"INSERT INTO Client_
                            (Nume, Prenume, Telefon, Email, DataInregistrarii)
                            VALUES
                            (@nume, @prenume, @telefon, @email, CURDATE())";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@nume", txtNume.Text.Trim());
                    cmd.Parameters.AddWithValue("@prenume", txtPrenume.Text.Trim());
                    cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Clientul a fost adaugat cu succes!");

                    // Actualizam tabelul
                    AfiseazaClienti();

                    // Curatam campurile
                    btnCurata_Click(sender, e);
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Acest email exista deja in baza de date!");
                }
                else
                {
                    MessageBox.Show("Eroare MySQL: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message);
            }
        }

        private void dgvClienti_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow rand = dgvClienti.Rows[e.RowIndex];

                idClientSelectat = Convert.ToInt32(rand.Cells["ID_Client"].Value);

                txtNume.Text = rand.Cells["Nume"].Value.ToString();
                txtPrenume.Text = rand.Cells["Prenume"].Value.ToString();
                txtTelefon.Text = rand.Cells["Telefon"].Value.ToString();
                txtEmail.Text = rand.Cells["Email"].Value.ToString();
            }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (idClientSelectat == 0)
            {
                MessageBox.Show("Selectati un client din tabel!");
                return;
            }

            if (!ValideazaDate())
            {
                return;
            }

            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"UPDATE Client_
                             SET Nume = @nume,
                                 Prenume = @prenume,
                                 Telefon = @telefon,
                                 Email = @email
                             WHERE ID_Client = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@nume", txtNume.Text.Trim());
                    cmd.Parameters.AddWithValue("@prenume", txtPrenume.Text.Trim());
                    cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", idClientSelectat);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Clientul a fost modificat cu succes!");

                    AfiseazaClienti();

                    btnCurata_Click(sender, e);
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Acest email este deja utilizat de alt client!");
                }
                else
                {
                    MessageBox.Show("Eroare MySQL: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message);
            }
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (idClientSelectat == 0)
            {
                MessageBox.Show("Selectati un client din tabel!");
                return;
            }

            DialogResult rezultat = MessageBox.Show(
                "Sigur doriti sa stergeti acest client?",
                "Confirmare stergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (rezultat == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = db.GetConnection())
                    {
                        conn.Open();

                        string query = "DELETE FROM Client_ WHERE ID_Client = @id";

                        MySqlCommand cmd = new MySqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@id", idClientSelectat);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Clientul a fost sters cu succes!");

                        AfiseazaClienti();

                        btnCurata_Click(sender, e);
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1451)
                    {
                        MessageBox.Show(
                            "Clientul nu poate fi sters deoarece are programari sau alte inregistrari asociate!"
                        );
                    }
                    else
                    {
                        MessageBox.Show("Eroare MySQL: " + ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare: " + ex.Message);
                }
            }
        }
    }
}
