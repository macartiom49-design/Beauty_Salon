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
    public partial class FormServiciu : Form
    {
        Database db = new Database();

        int idServiciuSelectat = 0;

        // tabelul complet incarcat din baza de date (folosit la cautare)
        DataTable tabelServicii;
        public FormServiciu()
        {
            InitializeComponent();
        }
        private void AfiseazaServicii()
        {
            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM TipServiciu";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);

                    DataTable tabel = new DataTable();

                    adapter.Fill(tabel);

                    tabelServicii = tabel;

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
            dgvServicii.DataSource = Cautare.Filtreaza(tabelServicii, txtCauta.Text);
        }

        private void txtCauta_TextChanged(object sender, EventArgs e)
        {
            AplicaFiltru();
        }

        private void FormServiciu_Load(object sender, EventArgs e)
        {
            Tema.Aplica(this, "servicii.jpg");

            AfiseazaServicii();

            dgvServicii.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServicii.MultiSelect = false;
            dgvServicii.ReadOnly = true;
            dgvServicii.AllowUserToAddRows = false;
        }
        private bool ValideazaDate()
        {
            string errors = "";

            string denumire = txtDenumire.Text.Trim();
            string descriere = txtDescriere.Text.Trim();
            string pretText = txtPret.Text.Trim();

            decimal pret;

            if (denumire.Length < 2)
            {
                errors += "Denumirea trebuie sa contina minimum 2 caractere!\n";
            }

            if (descriere.Length < 5)
            {
                errors += "Descrierea trebuie sa contina minimum 5 caractere!\n";
            }

            if (pretText == "")
            {
                errors += "Pretul este obligatoriu!\n";
            }
            else if (!decimal.TryParse(pretText, out pret))
            {
                errors += "Pretul trebuie sa fie un numar valid!\n";
            }
            else if (pret <= 0)
            {
                errors += "Pretul trebuie sa fie mai mare decat 0!\n";
            }

            if (nudDurata.Value <= 0)
            {
                errors += "Durata trebuie sa fie mai mare decat 0!\n";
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
                return;

            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"INSERT INTO TipServiciu
                            (Denumire, Descriere, Pret, DurataMinute, Activ)
                            VALUES
                            (@denumire, @descriere, @pret, @durata, @activ)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@denumire", txtDenumire.Text.Trim());
                    cmd.Parameters.AddWithValue("@descriere", txtDescriere.Text.Trim());

                    decimal pret = Convert.ToDecimal(txtPret.Text.Trim());

                    cmd.Parameters.AddWithValue("@pret", pret);
                    cmd.Parameters.AddWithValue("@durata", Convert.ToInt32(nudDurata.Value));
                    cmd.Parameters.AddWithValue("@activ", chkActiv.Checked);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Serviciul a fost adaugat cu succes!");

                    AfiseazaServicii();

                    btnCurata_Click(sender, e);
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Acest serviciu exista deja!");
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
            txtDenumire.Text = "";
            txtDescriere.Text = "";
            txtPret.Text = "";

            nudDurata.Value = 60;

            chkActiv.Checked = true;

            idServiciuSelectat = 0;

            dgvServicii.ClearSelection();

            txtDenumire.Focus();
        }

        private void dgvServicii_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow rand = dgvServicii.Rows[e.RowIndex];

                idServiciuSelectat = Convert.ToInt32(rand.Cells["ID_Serviciu"].Value);

                txtDenumire.Text = rand.Cells["Denumire"].Value.ToString();
                txtDescriere.Text = rand.Cells["Descriere"].Value.ToString();
                txtPret.Text = rand.Cells["Pret"].Value.ToString();

                // durata din baza de date poate iesi din limitele controlului
                decimal durata = Convert.ToDecimal(rand.Cells["DurataMinute"].Value);
                nudDurata.Value = Math.Min(nudDurata.Maximum, Math.Max(nudDurata.Minimum, durata));

                chkActiv.Checked = Convert.ToBoolean(rand.Cells["Activ"].Value);
            }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (idServiciuSelectat == 0)
            {
                MessageBox.Show("Selectati un serviciu din tabel!");
                return;
            }

            if (!ValideazaDate())
                return;

            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"UPDATE TipServiciu
                             SET Denumire = @denumire,
                                 Descriere = @descriere,
                                 Pret = @pret,
                                 DurataMinute = @durata,
                                 Activ = @activ
                             WHERE ID_Serviciu = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@denumire", txtDenumire.Text.Trim());
                    cmd.Parameters.AddWithValue("@descriere", txtDescriere.Text.Trim());
                    cmd.Parameters.AddWithValue("@pret", Convert.ToDecimal(txtPret.Text.Trim()));
                    cmd.Parameters.AddWithValue("@durata", Convert.ToInt32(nudDurata.Value));
                    cmd.Parameters.AddWithValue("@activ", chkActiv.Checked);
                    cmd.Parameters.AddWithValue("@id", idServiciuSelectat);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Serviciul a fost modificat cu succes!");

                    AfiseazaServicii();

                    btnCurata_Click(sender, e);
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Exista deja un serviciu cu aceasta denumire!");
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
            if (idServiciuSelectat == 0)
            {
                MessageBox.Show("Selectati un serviciu din tabel!");
                return;
            }

            DialogResult rezultat = MessageBox.Show(
                "Sigur doriti sa stergeti acest serviciu?",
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

                        string query = "DELETE FROM TipServiciu WHERE ID_Serviciu = @id";

                        MySqlCommand cmd = new MySqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@id", idServiciuSelectat);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Serviciul a fost sters cu succes!");

                        AfiseazaServicii();

                        btnCurata_Click(sender, e);
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1451)
                    {
                        MessageBox.Show(
                            "Serviciul nu poate fi sters deoarece este asociat cu programari sau specializari!"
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
