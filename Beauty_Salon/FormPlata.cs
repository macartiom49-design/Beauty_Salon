using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Beauty_Salon
{
    public partial class FormPlata : Form
    {
        Database db = new Database();

        int idPlataSelectata = 0;

        // tabelul complet incarcat din baza de date (folosit la cautare)
        DataTable tabelPlati;

        // lista programarilor (cu pretul serviciului) pentru ComboBox
        DataTable tabelProgramari;

        public FormPlata()
        {
            InitializeComponent();
        }

        private void AfiseazaPlati()
        {
            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT
                                pl.ID_Plata,
                                pl.ID_Programare,
                                CONCAT(c.Nume, ' ', c.Prenume) AS Client,
                                t.Denumire AS Serviciu,
                                p.DataProgramarii,
                                pl.Suma,
                                pl.MetodaPlata,
                                pl.DataPlatii,
                                pl.StatusPlata
                            FROM Plata pl
                            INNER JOIN Programare p ON pl.ID_Programare = p.ID_Programare
                            INNER JOIN Client_ c ON p.ID_Client = c.ID_Client
                            INNER JOIN TipServiciu t ON p.ID_Serviciu = t.ID_Serviciu
                            ORDER BY pl.ID_Plata";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);

                    DataTable tabel = new DataTable();

                    adapter.Fill(tabel);

                    tabelPlati = tabel;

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
            dgvPlati.DataSource = Cautare.Filtreaza(tabelPlati, txtCauta.Text);
        }

        private void txtCauta_TextChanged(object sender, EventArgs e)
        {
            AplicaFiltru();
        }

        private void IncarcaProgramari()
        {
            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT
                                p.ID_Programare,
                                t.Pret,
                                CONCAT('#', CAST(p.ID_Programare AS CHAR), ' - ',
                                       c.Nume, ' ', c.Prenume, ' - ',
                                       t.Denumire, ' - ',
                                       DATE_FORMAT(p.DataProgramarii, '%d.%m.%Y')) AS Text
                            FROM Programare p
                            INNER JOIN Client_ c ON p.ID_Client = c.ID_Client
                            INNER JOIN TipServiciu t ON p.ID_Serviciu = t.ID_Serviciu
                            ORDER BY p.ID_Programare";

                    tabelProgramari = new DataTable();

                    new MySqlDataAdapter(query, conn).Fill(tabelProgramari);

                    cmbProgramare.DataSource = tabelProgramari;
                    cmbProgramare.DisplayMember = "Text";
                    cmbProgramare.ValueMember = "ID_Programare";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message);
            }
        }

        private void FormPlata_Load(object sender, EventArgs e)
        {
            Tema.Aplica(this, "plati.jpg");

            IncarcaProgramari();

            cmbMetoda.Items.AddRange(new object[] { "Card", "Numerar", "Transfer bancar" });
            cmbStatus.Items.AddRange(new object[] { "Neachitata", "Achitata" });

            AfiseazaPlati();

            dgvPlati.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPlati.MultiSelect = false;
            dgvPlati.ReadOnly = true;
            dgvPlati.AllowUserToAddRows = false;

            btnCurata_Click(sender, e);
        }

        // La alegerea programarii completam automat suma cu pretul serviciului
        private void cmbProgramare_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DataRowView rand = cmbProgramare.SelectedItem as DataRowView;

            if (rand != null)
            {
                txtSuma.Text = Convert.ToDecimal(rand["Pret"]).ToString("0.00");
            }
        }

        // La status "Achitata" data platii devine obligatorie
        private void cmbStatus_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbStatus.Text == "Achitata" && !dtpDataPlatii.Checked)
            {
                dtpDataPlatii.Value = DateTime.Now;
                dtpDataPlatii.Checked = true;
            }
        }

        private bool ValideazaDate()
        {
            string errors = "";

            string sumaText = txtSuma.Text.Trim();

            decimal suma;

            if (cmbProgramare.SelectedIndex < 0)
            {
                errors += "Selectati programarea!\n";
            }

            if (sumaText == "")
            {
                errors += "Suma este obligatorie!\n";
            }
            else if (!decimal.TryParse(sumaText, out suma))
            {
                errors += "Suma trebuie sa fie un numar valid!\n";
            }
            else if (suma < 0)
            {
                errors += "Suma nu poate fi negativa!\n";
            }

            if (cmbMetoda.SelectedIndex < 0)
            {
                errors += "Selectati metoda de plata!\n";
            }

            if (cmbStatus.SelectedIndex < 0)
            {
                errors += "Selectati statusul platii!\n";
            }
            else if (cmbStatus.Text == "Achitata" && !dtpDataPlatii.Checked)
            {
                errors += "Pentru o plata achitata trebuie completata data platii!\n";
            }

            if (dtpDataPlatii.Checked && dtpDataPlatii.Value > DateTime.Now)
            {
                errors += "Data platii nu poate fi in viitor!\n";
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

        // Data platii este NULL daca nu este bifata
        private object DataPlatii()
        {
            if (dtpDataPlatii.Checked)
            {
                return dtpDataPlatii.Value;
            }

            return DBNull.Value;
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

                    string query = @"INSERT INTO Plata
                            (ID_Programare, Suma, MetodaPlata, DataPlatii, StatusPlata)
                            VALUES
                            (@programare, @suma, @metoda, @data, @status)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@programare", cmbProgramare.SelectedValue);
                    cmd.Parameters.AddWithValue("@suma", Convert.ToDecimal(txtSuma.Text.Trim()));
                    cmd.Parameters.AddWithValue("@metoda", cmbMetoda.Text);
                    cmd.Parameters.AddWithValue("@data", DataPlatii());
                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Plata a fost adaugata cu succes!");

                    AfiseazaPlati();

                    btnCurata_Click(sender, e);
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Pentru aceasta programare exista deja o plata!");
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
            cmbProgramare.SelectedIndex = -1;

            txtSuma.Text = "";

            cmbMetoda.SelectedIndex = -1;
            cmbStatus.SelectedItem = "Neachitata";

            dtpDataPlatii.Value = DateTime.Now;
            dtpDataPlatii.Checked = false;

            idPlataSelectata = 0;

            dgvPlati.ClearSelection();

            cmbProgramare.Focus();
        }

        private void dgvPlati_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow rand = dgvPlati.Rows[e.RowIndex];

                idPlataSelectata = Convert.ToInt32(rand.Cells["ID_Plata"].Value);

                cmbProgramare.SelectedValue = rand.Cells["ID_Programare"].Value;

                txtSuma.Text = Convert.ToDecimal(rand.Cells["Suma"].Value).ToString("0.00");

                cmbMetoda.SelectedItem = rand.Cells["MetodaPlata"].Value.ToString();
                cmbStatus.SelectedItem = rand.Cells["StatusPlata"].Value.ToString();

                if (rand.Cells["DataPlatii"].Value == DBNull.Value)
                {
                    dtpDataPlatii.Value = DateTime.Now;
                    dtpDataPlatii.Checked = false;
                }
                else
                {
                    dtpDataPlatii.Value = Convert.ToDateTime(rand.Cells["DataPlatii"].Value);
                    dtpDataPlatii.Checked = true;
                }
            }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (idPlataSelectata == 0)
            {
                MessageBox.Show("Selectati o plata din tabel!");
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

                    string query = @"UPDATE Plata
                             SET ID_Programare = @programare,
                                 Suma = @suma,
                                 MetodaPlata = @metoda,
                                 DataPlatii = @data,
                                 StatusPlata = @status
                             WHERE ID_Plata = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@programare", cmbProgramare.SelectedValue);
                    cmd.Parameters.AddWithValue("@suma", Convert.ToDecimal(txtSuma.Text.Trim()));
                    cmd.Parameters.AddWithValue("@metoda", cmbMetoda.Text);
                    cmd.Parameters.AddWithValue("@data", DataPlatii());
                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text);
                    cmd.Parameters.AddWithValue("@id", idPlataSelectata);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Plata a fost modificata cu succes!");

                    AfiseazaPlati();

                    btnCurata_Click(sender, e);
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Pentru aceasta programare exista deja o alta plata!");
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
            if (idPlataSelectata == 0)
            {
                MessageBox.Show("Selectati o plata din tabel!");
                return;
            }

            DialogResult rezultat = MessageBox.Show(
                "Sigur doriti sa stergeti aceasta plata?",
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

                        string query = "DELETE FROM Plata WHERE ID_Plata = @id";

                        MySqlCommand cmd = new MySqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@id", idPlataSelectata);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Plata a fost stearsa cu succes!");

                        AfiseazaPlati();

                        btnCurata_Click(sender, e);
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
        }
    }
}
