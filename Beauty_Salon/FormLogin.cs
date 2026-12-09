using System;
using System.Drawing;
using System.Windows.Forms;

namespace Beauty_Salon
{
    // Pagina de autentificare:
    //  - administratorul introduce utilizatorul si parola (acces complet)
    //  - vizitatorul intra fara cont si poate doar sa vada datele
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            BackColor = Tema.Fundal;
            ForeColor = Tema.Text;
            Icon = Tema.Pictograma();

            pnlImagine.BackgroundImage = Tema.ImagineAcoperire(
                Tema.Imagine("login.jpg"), pnlImagine.Width, pnlImagine.Height);

            picLogo.Image = Tema.Logo(64);
            lblSalon.Text = Tema.DenumireSalon;
            lblSalon.ForeColor = Tema.AccentInchis;
            lblBunVenit.ForeColor = Tema.TextSecundar;
            lblSau.ForeColor = Tema.TextSecundar;
            lblUtilizator.Font = new Font("Segoe UI Semibold", 9f);
            lblParola.Font = new Font("Segoe UI Semibold", 9f);
            lblEroare.ForeColor = Tema.Rosu;

            Tema.StilizeazaButon(btnLogin);
            btnLogin.BackColor = Tema.Accent;
            btnLogin.FlatAppearance.MouseOverBackColor = Tema.AccentInchis;

            Tema.StilizeazaButon(btnVizitator);

            try
            {
                Sesiune.PregatesteTabelUtilizatori();
            }
            catch (Exception ex)
            {
                lblEroare.Text = "Nu se poate conecta la baza de date: " + ex.Message;
            }

            txtUtilizator.Select();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string utilizator = txtUtilizator.Text.Trim();
            string parola = txtParola.Text;

            if (utilizator == "" || parola == "")
            {
                lblEroare.Text = "Introduceti utilizatorul si parola!";
                return;
            }

            try
            {
                if (Sesiune.Autentifica(utilizator, parola))
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    lblEroare.Text = "Utilizator sau parola gresita!";
                    txtParola.Text = "";
                    txtParola.Focus();
                }
            }
            catch (Exception ex)
            {
                lblEroare.Text = "Eroare: " + ex.Message;
            }
        }

        private void btnVizitator_Click(object sender, EventArgs e)
        {
            Sesiune.ConecteazaVizitator();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
