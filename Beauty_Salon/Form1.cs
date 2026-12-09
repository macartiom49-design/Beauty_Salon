using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Beauty_Salon
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void clienti_btn_Click(object sender, EventArgs e)
        {
            FormClient f = new FormClient();
            f.ShowDialog();
        }

        private void dservicii_btn_Click(object sender, EventArgs e)
        {
            FormServiciu f = new FormServiciu();
            f.ShowDialog();
        }

        private void reviewuri_btn_Click(object sender, EventArgs e)
        {
            FormReview f = new FormReview();
            f.ShowDialog();
        }

        private void informatii_btn_Click(object sender, EventArgs e)
        {
            FormInformatie f = new FormInformatie();
            f.ShowDialog();
        }

        private void plati_btn_Click(object sender, EventArgs e)
        {
            FormPlata f = new FormPlata();
            f.ShowDialog();
        }

        private void specialisti_btn_Click(object sender, EventArgs e)
        {
            FormSpecialist f = new FormSpecialist();
            f.ShowDialog();
        }

        private void programari_btn_Click(object sender, EventArgs e)
        {
            Formprogramare f = new Formprogramare();
            f.ShowDialog();
        }
    }
}

/*using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Restaurant
{
    public partial class Register : Form
    {
        Form1 motherForm;
        string errors = "";
        public Register(Form1 f)
        {
            InitializeComponent();
            motherForm = f;
        }

        private void Register_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox2.Text != textBox3.Text) errors += "Parolele nu concid!\n";
            if (textBox1.Text.Length < 3) errors += "Numele utilizatorului trebuie sa contina minimum 3 caractere!\n";
            if (textBox1.Text[0]<'A' || textBox1.Text[0]>'Z') errors += "Numele utilizatorului trebuie sa se inceapa cu litera majuscula!\n";
            for (int i = 0; i < textBox1.Text.Length; i++)
                if (!Char.IsLetter(textBox1.Text[i]) && !Char.IsDigit(textBox1.Text[i]) && textBox1.Text[i] != '_')
                {
                    errors += "Nume utilizator contine caractere nepermise!\n";
                    break;
                }
            if (errors == "")
            {
                motherForm.con.Open();
                SqlCommand insFrom = new SqlCommand($"INSERT INTO Utilizatori(Username, Passw, Email, Birthday, Adress) VALUES('{textBox1.Text}', '{textBox2.Text}', '{textBox4.Text}','{dateTimePicker1.Value.ToString("yyyy-MM-dd")}','{textBox5.Text}')", motherForm.con);
                insFrom.ExecuteNonQuery();
                MessageBox.Show($"Utilizator {textBox1.Text} a fost adaugat cu succes!!!");
                Authorise f = (Authorise)this.Owner;
                f.textBox1.Text = textBox1.Text;
                f.textBox2.Text = textBox2.Text;
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                dateTimePicker1.Value = DateTime.Now;
                motherForm.con.Close();
               
            }
            else MessageBox.Show(this, errors, "Atentie!", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
*/
