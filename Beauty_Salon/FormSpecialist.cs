using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;
using MySql.Data.MySqlClient;

namespace Beauty_Salon
{
    public partial class FormSpecialist : Form
    {
        Database db = new Database();

        int idSpecialistSelectat = 0;

        // tabelul complet incarcat din baza de date (folosit la cautare)
        DataTable tabelSpecialisti;
        public FormSpecialist()
        {
            InitializeComponent();
        }
        private void AfiseazaSpecialisti()
        {
            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM Specialist";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);

                    DataTable tabel = new DataTable();

                    adapter.Fill(tabel);

                    tabelSpecialisti = tabel;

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
            dgvSpecialisti.DataSource = Cautare.Filtreaza(tabelSpecialisti, txtCauta.Text);
        }

        private void txtCauta_TextChanged(object sender, EventArgs e)
        {
            AplicaFiltru();
        }

        private void FormSpecialist_Load(object sender, EventArgs e)
        {
        AfiseazaSpecialisti();

        dgvSpecialisti.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSpecialisti.MultiSelect = false;
        dgvSpecialisti.ReadOnly = true;
        dgvSpecialisti.AllowUserToAddRows = false;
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

            // Validare data angajarii
            if (dtpDataAngajarii.Value.Date > DateTime.Today)
            {
                errors += "Data angajarii nu poate fi in viitor!\n";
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


        private void btnAdauga_Click(object sender, EventArgs e)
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

                    string query = @"INSERT INTO Specialist
                            (Nume, Prenume, Telefon, Email, DataAngajarii, Activ)
                            VALUES
                            (@nume, @prenume, @telefon, @email, @data, @activ)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@nume", txtNume.Text.Trim());
                    cmd.Parameters.AddWithValue("@prenume", txtPrenume.Text.Trim());
                    cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@data", dtpDataAngajarii.Value.Date);
                    cmd.Parameters.AddWithValue("@activ", chkActiv.Checked);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Specialistul a fost adaugat cu succes!");

                    AfiseazaSpecialisti();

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

        private void btnCurata_Click(object sender, EventArgs e)
        {
            txtNume.Text = "";
            txtPrenume.Text = "";
            txtTelefon.Text = "";
            txtEmail.Text = "";

            dtpDataAngajarii.Value = DateTime.Today;

            chkActiv.Checked = true;

            idSpecialistSelectat = 0;

            dgvSpecialisti.ClearSelection();

            txtNume.Focus();
        }

        private void dgvSpecialisti_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow rand = dgvSpecialisti.Rows[e.RowIndex];

                idSpecialistSelectat = Convert.ToInt32(rand.Cells["ID_Specialist"].Value);

                txtNume.Text = rand.Cells["Nume"].Value.ToString();
                txtPrenume.Text = rand.Cells["Prenume"].Value.ToString();
                txtTelefon.Text = rand.Cells["Telefon"].Value.ToString();
                txtEmail.Text = rand.Cells["Email"].Value.ToString();

                dtpDataAngajarii.Value = Convert.ToDateTime(rand.Cells["DataAngajarii"].Value);

                chkActiv.Checked = Convert.ToBoolean(rand.Cells["Activ"].Value);
            }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (idSpecialistSelectat == 0)
            {
                MessageBox.Show("Selectati un specialist din tabel!");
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

                    string query = @"UPDATE Specialist
                             SET Nume = @nume,
                                 Prenume = @prenume,
                                 Telefon = @telefon,
                                 Email = @email,
                                 DataAngajarii = @data,
                                 Activ = @activ
                             WHERE ID_Specialist = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@nume", txtNume.Text.Trim());
                    cmd.Parameters.AddWithValue("@prenume", txtPrenume.Text.Trim());
                    cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@data", dtpDataAngajarii.Value.Date);
                    cmd.Parameters.AddWithValue("@activ", chkActiv.Checked);
                    cmd.Parameters.AddWithValue("@id", idSpecialistSelectat);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Specialistul a fost modificat cu succes!");

                    AfiseazaSpecialisti();

                    btnCurata_Click(sender, e);
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Acest email este deja utilizat de alt specialist!");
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
            if (idSpecialistSelectat == 0)
            {
                MessageBox.Show("Selectati un specialist din tabel!");
                return;
            }

            DialogResult rezultat = MessageBox.Show(
                "Sigur doriti sa stergeti acest specialist?",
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

                        string query = "DELETE FROM Specialist WHERE ID_Specialist = @id";

                        MySqlCommand cmd = new MySqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@id", idSpecialistSelectat);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Specialistul a fost sters cu succes!");

                        AfiseazaSpecialisti();

                        btnCurata_Click(sender, e);
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1451)
                    {
                        MessageBox.Show(
                            "Specialistul nu poate fi sters deoarece are programari sau specializari asociate!"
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
