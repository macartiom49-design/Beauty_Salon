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
    public partial class FormReview : Form
    {
        Database db = new Database();

        int idReviewSelectat = 0;

        // tabelul complet incarcat din baza de date (folosit la cautare)
        DataTable tabelReviewuri;

        public FormReview()
        {
            InitializeComponent();
        }

        private void AfiseazaReviewuri()
        {
            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT
                                r.ID_Review,
                                r.ID_Programare,
                                CONCAT(c.Nume, ' ', c.Prenume) AS Client,
                                t.Denumire AS Serviciu,
                                CONCAT(s.Nume, ' ', s.Prenume) AS Specialist,
                                r.Rating,
                                r.Comentariu,
                                r.DataReview
                            FROM Review r
                            INNER JOIN Client_ c ON r.ID_Client = c.ID_Client
                            INNER JOIN Programare p ON r.ID_Programare = p.ID_Programare
                            INNER JOIN TipServiciu t ON p.ID_Serviciu = t.ID_Serviciu
                            INNER JOIN Specialist s ON p.ID_Specialist = s.ID_Specialist
                            ORDER BY r.DataReview DESC";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);

                    DataTable tabel = new DataTable();

                    adapter.Fill(tabel);

                    tabelReviewuri = tabel;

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
            dgvReviewuri.DataSource = Cautare.Filtreaza(tabelReviewuri, txtCauta.Text);
        }

        private void txtCauta_TextChanged(object sender, EventArgs e)
        {
            AplicaFiltru();
        }

        // Programarile pentru care se poate lasa un review (clientul vine din programare)
        private void IncarcaProgramari()
        {
            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT
                                p.ID_Programare,
                                p.ID_Client,
                                p.Status_Prog,
                                CONCAT('#', CAST(p.ID_Programare AS CHAR), ' - ',
                                       c.Nume, ' ', c.Prenume, ' - ',
                                       t.Denumire, ' - ',
                                       DATE_FORMAT(p.DataProgramarii, '%d.%m.%Y'), ' (',
                                       p.Status_Prog, ')') AS Text
                            FROM Programare p
                            INNER JOIN Client_ c ON p.ID_Client = c.ID_Client
                            INNER JOIN TipServiciu t ON p.ID_Serviciu = t.ID_Serviciu
                            ORDER BY p.ID_Programare";

                    DataTable programari = new DataTable();

                    new MySqlDataAdapter(query, conn).Fill(programari);

                    cmbProgramare.DataSource = programari;
                    cmbProgramare.DisplayMember = "Text";
                    cmbProgramare.ValueMember = "ID_Programare";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message);
            }
        }

        private void FormReview_Load(object sender, EventArgs e)
        {
            Tema.Aplica(this, "reviewuri.jpg");

            IncarcaProgramari();

            AfiseazaReviewuri();

            dgvReviewuri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReviewuri.MultiSelect = false;
            dgvReviewuri.ReadOnly = true;
            dgvReviewuri.AllowUserToAddRows = false;

            btnCurata_Click(sender, e);
        }

        private bool ValideazaDate()
        {
            string errors = "";

            DataRowView programare = cmbProgramare.SelectedItem as DataRowView;

            if (programare == null)
            {
                errors += "Selectati programarea!\n";
            }
            else if (programare["Status_Prog"].ToString() != "Finalizata")
            {
                errors += "Review-ul se poate lasa doar pentru o programare finalizata!\n";
            }

            if (nudRating.Value < 1 || nudRating.Value > 5)
            {
                errors += "Rating-ul trebuie sa fie intre 1 si 5!\n";
            }

            if (txtComentariu.Text.Trim().Length > 0 && txtComentariu.Text.Trim().Length < 3)
            {
                errors += "Comentariul trebuie sa contina minimum 3 caractere!\n";
            }

            if (dtpDataReview.Value > DateTime.Now)
            {
                errors += "Data review-ului nu poate fi in viitor!\n";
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

        private object IdClientDinProgramare()
        {
            DataRowView programare = (DataRowView)cmbProgramare.SelectedItem;

            return programare["ID_Client"];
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

                    string query = @"INSERT INTO Review
                            (ID_Client, ID_Programare, Rating, Comentariu, DataReview)
                            VALUES
                            (@client, @programare, @rating, @comentariu, @data)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@client", IdClientDinProgramare());
                    cmd.Parameters.AddWithValue("@programare", cmbProgramare.SelectedValue);
                    cmd.Parameters.AddWithValue("@rating", Convert.ToInt32(nudRating.Value));
                    cmd.Parameters.AddWithValue("@comentariu", txtComentariu.Text.Trim());
                    cmd.Parameters.AddWithValue("@data", dtpDataReview.Value);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Review-ul a fost adaugat cu succes!");

                    AfiseazaReviewuri();

                    btnCurata_Click(sender, e);
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Pentru aceasta programare exista deja un review!");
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

            nudRating.Value = 5;

            txtComentariu.Text = "";

            dtpDataReview.Value = DateTime.Now;

            idReviewSelectat = 0;

            dgvReviewuri.ClearSelection();

            cmbProgramare.Focus();
        }

        private void dgvReviewuri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow rand = dgvReviewuri.Rows[e.RowIndex];

                idReviewSelectat = Convert.ToInt32(rand.Cells["ID_Review"].Value);

                cmbProgramare.SelectedValue = rand.Cells["ID_Programare"].Value;

                nudRating.Value = Convert.ToDecimal(rand.Cells["Rating"].Value);

                txtComentariu.Text = rand.Cells["Comentariu"].Value.ToString();

                dtpDataReview.Value = Convert.ToDateTime(rand.Cells["DataReview"].Value);
            }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (idReviewSelectat == 0)
            {
                MessageBox.Show("Selectati un review din tabel!");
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

                    string query = @"UPDATE Review
                             SET ID_Client = @client,
                                 ID_Programare = @programare,
                                 Rating = @rating,
                                 Comentariu = @comentariu,
                                 DataReview = @data
                             WHERE ID_Review = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@client", IdClientDinProgramare());
                    cmd.Parameters.AddWithValue("@programare", cmbProgramare.SelectedValue);
                    cmd.Parameters.AddWithValue("@rating", Convert.ToInt32(nudRating.Value));
                    cmd.Parameters.AddWithValue("@comentariu", txtComentariu.Text.Trim());
                    cmd.Parameters.AddWithValue("@data", dtpDataReview.Value);
                    cmd.Parameters.AddWithValue("@id", idReviewSelectat);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Review-ul a fost modificat cu succes!");

                    AfiseazaReviewuri();

                    btnCurata_Click(sender, e);
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Pentru aceasta programare exista deja un alt review!");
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
            if (idReviewSelectat == 0)
            {
                MessageBox.Show("Selectati un review din tabel!");
                return;
            }

            DialogResult rezultat = MessageBox.Show(
                "Sigur doriti sa stergeti acest review?",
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

                        string query = "DELETE FROM Review WHERE ID_Review = @id";

                        MySqlCommand cmd = new MySqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@id", idReviewSelectat);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Review-ul a fost sters cu succes!");

                        AfiseazaReviewuri();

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
