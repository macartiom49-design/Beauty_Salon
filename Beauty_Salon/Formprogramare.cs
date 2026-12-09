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
    public partial class Formprogramare : Form
    {
        Database db = new Database();

        int idProgramareSelectata = 0;

        // tabelul complet incarcat din baza de date (folosit la cautare)
        DataTable tabelProgramari;

        public Formprogramare()
        {
            InitializeComponent();
        }

        private void AfiseazaProgramari()
        {
            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT
                                p.ID_Programare,
                                p.ID_Client,
                                p.ID_Specialist,
                                p.ID_Serviciu,
                                CONCAT(c.Nume, ' ', c.Prenume) AS Client,
                                CONCAT(s.Nume, ' ', s.Prenume) AS Specialist,
                                t.Denumire AS Serviciu,
                                p.DataProgramarii,
                                p.OraProgramarii,
                                p.Status_Prog,
                                p.Observatii
                            FROM Programare p
                            INNER JOIN Client_ c ON p.ID_Client = c.ID_Client
                            INNER JOIN Specialist s ON p.ID_Specialist = s.ID_Specialist
                            INNER JOIN TipServiciu t ON p.ID_Serviciu = t.ID_Serviciu
                            ORDER BY p.DataProgramarii, p.OraProgramarii";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);

                    DataTable tabel = new DataTable();

                    adapter.Fill(tabel);

                    tabelProgramari = tabel;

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
            dgvProgramari.DataSource = Cautare.Filtreaza(tabelProgramari, txtCauta.Text);

            // ID-urile sunt necesare la selectie, dar nu trebuie afisate
            string[] coloaneAscunse = { "ID_Client", "ID_Specialist", "ID_Serviciu" };

            foreach (string coloana in coloaneAscunse)
            {
                if (dgvProgramari.Columns.Contains(coloana))
                {
                    dgvProgramari.Columns[coloana].Visible = false;
                }
            }
        }

        private void txtCauta_TextChanged(object sender, EventArgs e)
        {
            AplicaFiltru();
        }

        // Incarca listele pentru ComboBox-uri (clienti, specialisti, servicii)
        private void IncarcaListe()
        {
            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    DataTable clienti = new DataTable();
                    new MySqlDataAdapter(
                        "SELECT ID_Client, CONCAT(Nume, ' ', Prenume) AS Text FROM Client_ ORDER BY Nume, Prenume",
                        conn).Fill(clienti);

                    cmbClient.DataSource = clienti;
                    cmbClient.DisplayMember = "Text";
                    cmbClient.ValueMember = "ID_Client";

                    DataTable specialisti = new DataTable();
                    new MySqlDataAdapter(
                        "SELECT ID_Specialist, Activ, CONCAT(Nume, ' ', Prenume) AS Text FROM Specialist ORDER BY Nume, Prenume",
                        conn).Fill(specialisti);

                    cmbSpecialist.DataSource = specialisti;
                    cmbSpecialist.DisplayMember = "Text";
                    cmbSpecialist.ValueMember = "ID_Specialist";

                    DataTable servicii = new DataTable();
                    new MySqlDataAdapter(
                        "SELECT ID_Serviciu, Activ, DurataMinute, Denumire AS Text FROM TipServiciu ORDER BY Denumire",
                        conn).Fill(servicii);

                    cmbServiciu.DataSource = servicii;
                    cmbServiciu.DisplayMember = "Text";
                    cmbServiciu.ValueMember = "ID_Serviciu";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message);
            }
        }

        private void Formprogramare_Load(object sender, EventArgs e)
        {
            Tema.Aplica(this, "programari.jpg");

            IncarcaListe();

            cmbStatus.Items.AddRange(new object[] { "In asteptare", "Confirmata", "Finalizata", "Anulata" });

            AfiseazaProgramari();

            dgvProgramari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProgramari.MultiSelect = false;
            dgvProgramari.ReadOnly = true;
            dgvProgramari.AllowUserToAddRows = false;

            btnCurata_Click(sender, e);
        }

        private TimeSpan OraSelectata()
        {
            return new TimeSpan(dtpOra.Value.Hour, dtpOra.Value.Minute, 0);
        }

        // idCurent = 0 la adaugare, ID-ul programarii selectate la modificare
        private bool ValideazaDate(int idCurent)
        {
            string errors = "";

            if (cmbClient.SelectedIndex < 0)
            {
                errors += "Selectati clientul!\n";
            }

            if (cmbSpecialist.SelectedIndex < 0)
            {
                errors += "Selectati specialistul!\n";
            }

            if (cmbServiciu.SelectedIndex < 0)
            {
                errors += "Selectati serviciul!\n";
            }

            if (cmbStatus.SelectedIndex < 0)
            {
                errors += "Selectati statusul programarii!\n";
            }

            // O programare noua nu poate fi facuta in trecut
            if (idCurent == 0 && dtpData.Value.Date < DateTime.Today)
            {
                errors += "Data programarii nu poate fi in trecut!\n";
            }

            // La o programare noua nu se pot alege specialisti sau servicii inactive
            if (idCurent == 0)
            {
                if (EsteInactiv(cmbSpecialist))
                {
                    errors += "Specialistul selectat nu mai este activ!\n";
                }

                if (EsteInactiv(cmbServiciu))
                {
                    errors += "Serviciul selectat nu mai este activ!\n";
                }
            }

            if (txtObservatii.Text.Trim().Length > 500)
            {
                errors += "Observatiile pot contine maximum 500 de caractere!\n";
            }

            if (errors == "")
            {
                errors += VerificaProgramul();
                errors += VerificaSpecialistLiber(idCurent);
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

        private bool EsteInactiv(ComboBox cmb)
        {
            DataRowView rand = cmb.SelectedItem as DataRowView;

            return rand != null && !Convert.ToBoolean(rand["Activ"]);
        }

        // Durata serviciului selectat (in minute)
        private int DurataServiciu()
        {
            DataRowView rand = cmbServiciu.SelectedItem as DataRowView;

            return rand == null ? 0 : Convert.ToInt32(rand["DurataMinute"]);
        }

        // Programarea (inceput + durata serviciului) trebuie sa fie in programul salonului
        private string VerificaProgramul()
        {
            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT OraDeschidere, OraInchidere FROM InformatieSalon ORDER BY ID_Informatie LIMIT 1";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            TimeSpan deschidere = (TimeSpan)reader["OraDeschidere"];
                            TimeSpan inchidere = (TimeSpan)reader["OraInchidere"];
                            TimeSpan ora = OraSelectata();
                            TimeSpan sfarsit = ora.Add(TimeSpan.FromMinutes(DurataServiciu()));

                            if (ora < deschidere || sfarsit > inchidere)
                            {
                                return "Programarea (ora + durata serviciului) trebuie sa fie in programul salonului ("
                                    + deschidere.ToString(@"hh\:mm") + " - "
                                    + inchidere.ToString(@"hh\:mm") + ")!\n";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return "Eroare la verificarea programului: " + ex.Message + "\n";
            }

            return "";
        }

        // Specialistul nu poate avea doua programari active la aceeasi data si ora
        private string VerificaSpecialistLiber(int idCurent)
        {
            if (cmbStatus.Text == "Anulata")
            {
                return "";
            }

            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT COUNT(*) FROM Programare
                             WHERE ID_Specialist = @specialist
                               AND DataProgramarii = @data
                               AND OraProgramarii = @ora
                               AND Status_Prog <> 'Anulata'
                               AND ID_Programare <> @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@specialist", cmbSpecialist.SelectedValue);
                    cmd.Parameters.AddWithValue("@data", dtpData.Value.Date);
                    cmd.Parameters.AddWithValue("@ora", OraSelectata());
                    cmd.Parameters.AddWithValue("@id", idCurent);

                    int nr = Convert.ToInt32(cmd.ExecuteScalar());

                    if (nr > 0)
                    {
                        return "Specialistul are deja o programare la aceasta data si ora!\n";
                    }
                }
            }
            catch (Exception ex)
            {
                return "Eroare la verificarea disponibilitatii: " + ex.Message + "\n";
            }

            return "";
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (!ValideazaDate(0))
            {
                return;
            }

            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"INSERT INTO Programare
                            (ID_Client, ID_Specialist, ID_Serviciu,
                             DataProgramarii, OraProgramarii, Status_Prog, Observatii)
                            VALUES
                            (@client, @specialist, @serviciu, @data, @ora, @status, @observatii)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@client", cmbClient.SelectedValue);
                    cmd.Parameters.AddWithValue("@specialist", cmbSpecialist.SelectedValue);
                    cmd.Parameters.AddWithValue("@serviciu", cmbServiciu.SelectedValue);
                    cmd.Parameters.AddWithValue("@data", dtpData.Value.Date);
                    cmd.Parameters.AddWithValue("@ora", OraSelectata());
                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text);
                    cmd.Parameters.AddWithValue("@observatii", txtObservatii.Text.Trim());

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Programarea a fost adaugata cu succes!");

                    AfiseazaProgramari();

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

        private void btnCurata_Click(object sender, EventArgs e)
        {
            cmbClient.SelectedIndex = -1;
            cmbSpecialist.SelectedIndex = -1;
            cmbServiciu.SelectedIndex = -1;

            dtpData.Value = DateTime.Today;
            dtpOra.Value = DateTime.Today.AddHours(10);

            cmbStatus.SelectedItem = "In asteptare";

            txtObservatii.Text = "";

            idProgramareSelectata = 0;

            dgvProgramari.ClearSelection();

            cmbClient.Focus();
        }

        private void dgvProgramari_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow rand = dgvProgramari.Rows[e.RowIndex];

                idProgramareSelectata = Convert.ToInt32(rand.Cells["ID_Programare"].Value);

                cmbClient.SelectedValue = rand.Cells["ID_Client"].Value;
                cmbSpecialist.SelectedValue = rand.Cells["ID_Specialist"].Value;
                cmbServiciu.SelectedValue = rand.Cells["ID_Serviciu"].Value;

                dtpData.Value = Convert.ToDateTime(rand.Cells["DataProgramarii"].Value);
                dtpOra.Value = DateTime.Today.Add((TimeSpan)rand.Cells["OraProgramarii"].Value);

                cmbStatus.SelectedItem = rand.Cells["Status_Prog"].Value.ToString();

                txtObservatii.Text = rand.Cells["Observatii"].Value.ToString();
            }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (idProgramareSelectata == 0)
            {
                MessageBox.Show("Selectati o programare din tabel!");
                return;
            }

            if (!ValideazaDate(idProgramareSelectata))
            {
                return;
            }

            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"UPDATE Programare
                             SET ID_Client = @client,
                                 ID_Specialist = @specialist,
                                 ID_Serviciu = @serviciu,
                                 DataProgramarii = @data,
                                 OraProgramarii = @ora,
                                 Status_Prog = @status,
                                 Observatii = @observatii
                             WHERE ID_Programare = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@client", cmbClient.SelectedValue);
                    cmd.Parameters.AddWithValue("@specialist", cmbSpecialist.SelectedValue);
                    cmd.Parameters.AddWithValue("@serviciu", cmbServiciu.SelectedValue);
                    cmd.Parameters.AddWithValue("@data", dtpData.Value.Date);
                    cmd.Parameters.AddWithValue("@ora", OraSelectata());
                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text);
                    cmd.Parameters.AddWithValue("@observatii", txtObservatii.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", idProgramareSelectata);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Programarea a fost modificata cu succes!");

                    AfiseazaProgramari();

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

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (idProgramareSelectata == 0)
            {
                MessageBox.Show("Selectati o programare din tabel!");
                return;
            }

            DialogResult rezultat = MessageBox.Show(
                "Sigur doriti sa stergeti aceasta programare?",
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

                        string query = "DELETE FROM Programare WHERE ID_Programare = @id";

                        MySqlCommand cmd = new MySqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@id", idProgramareSelectata);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Programarea a fost stearsa cu succes!");

                        AfiseazaProgramari();

                        btnCurata_Click(sender, e);
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1451)
                    {
                        MessageBox.Show(
                            "Programarea nu poate fi stearsa deoarece are o plata sau un review asociat!"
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
