using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Beauty_Salon
{
    // Pagina principala dupa autentificare: meniu lateral spre toate formularele,
    // numele si logo-ul salonului, cei mai noi specialisti, servicii si review-uri.
    public partial class FormDashboard : Form
    {
        Database db = new Database();

        // true daca utilizatorul a apasat "Deconectare" (se revine la pagina de login)
        public bool Deconectat { get; private set; }

        public FormDashboard()
        {
            InitializeComponent();
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            BackColor = Tema.Fundal;
            ForeColor = Tema.Text;
            Icon = Tema.Pictograma();

            // meniul lateral
            pnlSidebar.BackColor = Tema.Sidebar;
            picLogoMic.Image = Tema.Logo(48);
            lblSalonSidebar.ForeColor = Color.White;

            Button[] meniu = { btnAcasa, btnClienti, btnServicii, btnSpecialisti,
                               btnProgramari, btnPlati, btnReviewuri, btnInformatii };

            for (int i = 0; i < meniu.Length; i++)
            {
                Button b = meniu[i];
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = i % 2 == 0 ? Tema.Sidebar2 : Tema.Sidebar;
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(70, 62, 58);
                b.ForeColor = Color.White;
                b.Font = new Font("Segoe UI", 11.5f);
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(22, 0, 0, 0);
                b.Cursor = Cursors.Hand;
            }

            // butonul paginii curente este evidentiat
            btnAcasa.ForeColor = Tema.Accent;
            btnAcasa.Font = new Font("Segoe UI Semibold", 11.5f);

            lblUtilizator.ForeColor = Color.FromArgb(200, 190, 185);
            lblUtilizator.Text = Sesiune.EsteAdmin
                ? "Conectat ca: " + Sesiune.Utilizator + "\nRol: administrator"
                : "Conectat ca: vizitator\nRol: doar vizualizare";

            Tema.StilizeazaButon(btnDeconectare);
            btnDeconectare.BackColor = Tema.Accent;
            btnDeconectare.FlatAppearance.MouseOverBackColor = Tema.AccentInchis;

            // antet
            picLogo.Image = Tema.Logo(84);
            lblSalon.ForeColor = Tema.AccentInchis;
            lblBunVenit.ForeColor = Tema.Accent;
            lblData.ForeColor = Tema.TextSecundar;

            foreach (Label titlu in new[] { lblTitluSpecialisti, lblTitluServicii, lblTitluReviewuri })
            {
                titlu.Font = new Font("Segoe UI Semibold", 13f);
                titlu.ForeColor = Tema.Text;
            }

            picImagine.Image = Tema.ImagineAcoperire(Tema.Imagine("dashboard.jpg"), picImagine.Width, picImagine.Height);
            Tema.Rotunjeste(picImagine, 18);

            IncarcaDate();
        }

        // Reincarca toate informatiile afisate (apelat si dupa inchiderea unui formular)
        private void IncarcaDate()
        {
            Tema.DenumireSalon = null;   // recitim numele, poate a fost modificat

            Text = Tema.DenumireSalon + " - Dashboard";
            lblSalon.Text = Tema.DenumireSalon;
            lblSalonSidebar.Text = Tema.DenumireSalon;

            try
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    AfiseazaData(conn);
                    AfiseazaSpecialisti(conn);
                    AfiseazaServicii(conn);
                    AfiseazaReviewuri(conn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la incarcarea datelor: " + ex.Message);
            }
        }

        private DataTable Citeste(MySqlConnection conn, string query)
        {
            DataTable tabel = new DataTable();
            new MySqlDataAdapter(query, conn).Fill(tabel);
            return tabel;
        }

        private void AfiseazaData(MySqlConnection conn)
        {
            MySqlCommand cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM Programare WHERE DataProgramarii = CURDATE() AND Status_Prog <> 'Anulata'", conn);

            int azi = Convert.ToInt32(cmd.ExecuteScalar());

            string data = DateTime.Today.ToString("dddd, d MMMM yyyy", new CultureInfo("ro-RO"));

            lblData.Text = char.ToUpper(data[0]) + data.Substring(1) + "\nProgramări azi: " + azi;
        }

        private void AfiseazaSpecialisti(MySqlConnection conn)
        {
            string query = @"SELECT s.Nume, s.Prenume,
                                    GROUP_CONCAT(z.Denumire ORDER BY z.Denumire SEPARATOR ', ') AS Specializari
                             FROM Specialist s
                             LEFT JOIN Specializare z ON z.ID_Specialist = s.ID_Specialist
                             WHERE s.Activ = 1
                             GROUP BY s.ID_Specialist
                             ORDER BY s.DataAngajarii DESC, s.ID_Specialist DESC
                             LIMIT 4";

            DataTable tabel = Citeste(conn, query);

            flpSpecialisti.Controls.Clear();

            foreach (DataRow rand in tabel.Rows)
            {
                string nume = rand["Prenume"] + " " + rand["Nume"];
                string specializari = rand["Specializari"] == DBNull.Value
                    ? "specialist în înfrumusețare"
                    : rand["Specializari"].ToString().ToLower();

                Panel card = CreeazaCard(332, 64);

                Label initiale = new Label();
                initiale.Text = rand["Prenume"].ToString().Substring(0, 1) + rand["Nume"].ToString().Substring(0, 1);
                initiale.Font = new Font("Segoe UI Semibold", 11f);
                initiale.ForeColor = Color.White;
                initiale.BackColor = Tema.Accent;
                initiale.TextAlign = ContentAlignment.MiddleCenter;
                initiale.SetBounds(12, 12, 40, 40);
                Tema.Rotunjeste(initiale, 20);

                card.Controls.Add(initiale);
                card.Controls.Add(Eticheta(nume, new Font("Segoe UI Semibold", 11f), Tema.Text, 62, 10, 260, 22));
                card.Controls.Add(Eticheta(specializari, new Font("Segoe UI", 9.5f), Tema.AccentInchis, 62, 33, 260, 20));

                flpSpecialisti.Controls.Add(card);
            }

            if (tabel.Rows.Count == 0)
            {
                flpSpecialisti.Controls.Add(Eticheta("Nu există încă specialiști.", Font, Tema.TextSecundar, 0, 0, 300, 24));
            }
        }

        private void AfiseazaServicii(MySqlConnection conn)
        {
            DataTable tabel = Citeste(conn,
                "SELECT Denumire, Pret, DurataMinute FROM TipServiciu WHERE Activ = 1 ORDER BY Denumire LIMIT 5");

            flpServicii.Controls.Clear();

            foreach (DataRow rand in tabel.Rows)
            {
                Panel card = CreeazaCard(184, 66);

                string detalii = Convert.ToDecimal(rand["Pret"]).ToString("0.##") + " lei  ·  "
                                 + rand["DurataMinute"] + " min";

                card.Controls.Add(Eticheta(rand["Denumire"].ToString(), new Font("Segoe UI Semibold", 11f), Tema.Text, 14, 9, 165, 24));
                card.Controls.Add(Eticheta(detalii, new Font("Segoe UI", 9.5f), Tema.AccentInchis, 14, 35, 165, 20));

                flpServicii.Controls.Add(card);
            }

            if (tabel.Rows.Count == 0)
            {
                flpServicii.Controls.Add(Eticheta("Nu există încă servicii active.", Font, Tema.TextSecundar, 0, 0, 300, 24));
            }
        }

        private void AfiseazaReviewuri(MySqlConnection conn)
        {
            string query = @"SELECT r.Rating, r.Comentariu,
                                    CONCAT(c.Prenume, ' ', c.Nume) AS Client,
                                    t.Denumire AS Serviciu
                             FROM Review r
                             INNER JOIN Client_ c ON r.ID_Client = c.ID_Client
                             INNER JOIN Programare p ON r.ID_Programare = p.ID_Programare
                             INNER JOIN TipServiciu t ON p.ID_Serviciu = t.ID_Serviciu
                             ORDER BY r.DataReview DESC
                             LIMIT 3";

            DataTable tabel = Citeste(conn, query);

            flpReviewuri.Controls.Clear();

            foreach (DataRow rand in tabel.Rows)
            {
                int rating = Convert.ToInt32(rand["Rating"]);
                string comentariu = rand["Comentariu"].ToString().Trim();

                if (comentariu == "")
                {
                    comentariu = "Fără comentariu.";
                }
                else if (comentariu.Length > 80)
                {
                    comentariu = comentariu.Substring(0, 77) + "...";
                }

                Panel card = CreeazaCard(314, 116);

                card.Controls.Add(Eticheta(new string('★', rating) + new string('☆', 5 - rating),
                    new Font("Segoe UI Symbol", 15f), Color.FromArgb(245, 179, 1), 12, 6, 200, 30));
                card.Controls.Add(Eticheta("„" + comentariu + "”", new Font("Segoe UI Semibold", 10.5f), Tema.Text, 14, 38, 290, 44));
                card.Controls.Add(Eticheta("— " + rand["Client"] + ", " + rand["Serviciu"].ToString().ToLower(),
                    new Font("Segoe UI", 9f), Tema.TextSecundar, 14, 86, 290, 20));

                flpReviewuri.Controls.Add(card);
            }

            if (tabel.Rows.Count == 0)
            {
                flpReviewuri.Controls.Add(Eticheta("Nu există încă review-uri.", Font, Tema.TextSecundar, 0, 0, 300, 24));
            }
        }

        private Panel CreeazaCard(int latime, int inaltime)
        {
            Panel card = new Panel();
            card.Size = new Size(latime, inaltime);
            card.BackColor = Color.White;
            card.Margin = new Padding(0, 0, 8, 8);
            Tema.Rotunjeste(card, 12);
            return card;
        }

        private Label Eticheta(string text, Font font, Color culoare, int x, int y, int latime, int inaltime)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = font;
            l.ForeColor = culoare;
            l.BackColor = Color.Transparent;
            l.AutoEllipsis = true;
            l.SetBounds(x, y, latime, inaltime);
            return l;
        }

        // Deschide un formular si reincarca dashboard-ul dupa inchidere
        private void Deschide(Form formular)
        {
            using (formular)
            {
                formular.ShowDialog(this);
            }

            IncarcaDate();
        }

        private void btnAcasa_Click(object sender, EventArgs e)
        {
            IncarcaDate();
        }

        private void btnClienti_Click(object sender, EventArgs e)
        {
            Deschide(new FormClient());
        }

        private void btnServicii_Click(object sender, EventArgs e)
        {
            Deschide(new FormServiciu());
        }

        private void btnSpecialisti_Click(object sender, EventArgs e)
        {
            Deschide(new FormSpecialist());
        }

        private void btnProgramari_Click(object sender, EventArgs e)
        {
            Deschide(new Formprogramare());
        }

        private void btnPlati_Click(object sender, EventArgs e)
        {
            Deschide(new FormPlata());
        }

        private void btnReviewuri_Click(object sender, EventArgs e)
        {
            Deschide(new FormReview());
        }

        private void btnInformatii_Click(object sender, EventArgs e)
        {
            Deschide(new FormInformatie());
        }

        private void btnDeconectare_Click(object sender, EventArgs e)
        {
            Deconectat = true;
            Sesiune.Deconecteaza();
            Close();
        }
    }
}
