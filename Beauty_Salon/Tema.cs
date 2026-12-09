using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Beauty_Salon
{
    // Aspectul comun al aplicatiei: culori, fonturi, imagini si stilul controalelor.
    public static class Tema
    {
        public static readonly Color Fundal = Color.FromArgb(248, 228, 219);      // piersica deschis
        public static readonly Color Card = Color.White;
        public static readonly Color Accent = Color.FromArgb(240, 168, 64);       // portocaliu-auriu
        public static readonly Color AccentInchis = Color.FromArgb(214, 136, 34);
        public static readonly Color Sidebar = Color.FromArgb(37, 37, 40);
        public static readonly Color Sidebar2 = Color.FromArgb(47, 47, 51);
        public static readonly Color Text = Color.FromArgb(60, 48, 44);
        public static readonly Color TextSecundar = Color.FromArgb(140, 118, 110);
        public static readonly Color Rosu = Color.FromArgb(214, 88, 88);
        public static readonly Color RandAlternativ = Color.FromArgb(253, 244, 239);

        static string denumireSalon;

        // Numele salonului din tabelul InformatieSalon (citit o singura data)
        public static string DenumireSalon
        {
            get
            {
                if (denumireSalon == null)
                {
                    denumireSalon = "Beauty Salon";

                    try
                    {
                        using (MySqlConnection conn = new Database().GetConnection())
                        {
                            conn.Open();

                            MySqlCommand cmd = new MySqlCommand(
                                "SELECT DenumireSalon FROM InformatieSalon ORDER BY ID_Informatie LIMIT 1", conn);

                            object rezultat = cmd.ExecuteScalar();

                            if (rezultat != null && rezultat != DBNull.Value)
                            {
                                denumireSalon = rezultat.ToString();
                            }
                        }
                    }
                    catch
                    {
                        // daca baza de date nu raspunde pastram numele implicit
                    }
                }

                return denumireSalon;
            }
            set { denumireSalon = value; }
        }

        // Incarca o imagine din folderul Imagini (null daca lipseste)
        public static Image Imagine(string fisier)
        {
            string cale = Path.Combine(Application.StartupPath, "Imagini", fisier);

            if (!File.Exists(cale))
            {
                return null;
            }

            // citim prin memorie ca fisierul sa nu ramana blocat
            return Image.FromStream(new MemoryStream(File.ReadAllBytes(cale)));
        }

        // Decupeaza imaginea ca sa umple exact dimensiunea ceruta (fara deformare)
        public static Bitmap ImagineAcoperire(Image sursa, int latime, int inaltime)
        {
            Bitmap bmp = new Bitmap(Math.Max(1, latime), Math.Max(1, inaltime));

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                if (sursa == null)
                {
                    g.Clear(Accent);
                    return bmp;
                }

                float scara = Math.Max((float)latime / sursa.Width, (float)inaltime / sursa.Height);
                float w = sursa.Width * scara;
                float h = sursa.Height * scara;

                g.DrawImage(sursa, (latime - w) / 2, (inaltime - h) / 2, w, h);
            }

            return bmp;
        }

        // Logo-ul salonului: o floare de lotus alba pe un cerc auriu
        public static Bitmap Logo(int marime)
        {
            Bitmap bmp = new Bitmap(marime, marime);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (LinearGradientBrush fundal = new LinearGradientBrush(
                    new Rectangle(0, 0, marime, marime), Color.FromArgb(247, 190, 92), AccentInchis, 45f))
                {
                    g.FillEllipse(fundal, 1, 1, marime - 3, marime - 3);
                }

                float c = marime / 2f;
                float lungime = marime * 0.30f;
                float latime = marime * 0.13f;

                using (SolidBrush petala = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
                {
                    // petale rotite in jurul centrului, ca un evantai
                    for (int unghi = -80; unghi <= 80; unghi += 40)
                    {
                        GraphicsState stare = g.Save();
                        g.TranslateTransform(c, c + marime * 0.12f);
                        g.RotateTransform(unghi);
                        g.FillEllipse(petala, -latime / 2, -lungime, latime, lungime);
                        g.Restore(stare);
                    }

                    g.FillEllipse(petala, c - marime * 0.22f, c + marime * 0.10f, marime * 0.44f, marime * 0.10f);
                }
            }

            return bmp;
        }

        public static Icon Pictograma()
        {
            using (Bitmap bmp = Logo(64))
            {
                return Icon.FromHandle(bmp.GetHicon());
            }
        }

        // Colturi rotunjite pentru panouri ("carduri")
        public static void Rotunjeste(Control control, int raza)
        {
            Action aplica = () =>
            {
                GraphicsPath cale = new GraphicsPath();
                Rectangle r = new Rectangle(0, 0, control.Width, control.Height);
                int d = raza * 2;

                cale.AddArc(r.X, r.Y, d, d, 180, 90);
                cale.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                cale.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                cale.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                cale.CloseFigure();

                control.Region = new Region(cale);
            };

            aplica();
            control.Resize += (s, e) => aplica();
        }

        // Aplica tema pe un formular de gestiune (clienti, servicii, ...)
        public static void Aplica(Form form, string imagine)
        {
            form.BackColor = Fundal;
            form.ForeColor = Text;
            form.Icon = Pictograma();

            Control[] panouImagine = form.Controls.Find("pnlImagine", false);

            if (panouImagine.Length > 0)
            {
                PregatestePanouImagine((Panel)panouImagine[0], imagine);
            }

            StilizeazaControale(form.Controls);

            Permisiuni.Aplica(form);

            // la deschidere cursorul sta in caseta de cautare (nu selecteaza textul din primul camp)
            form.Shown += (s, e) =>
            {
                Control[] cauta = form.Controls.Find("txtCauta", true);
                form.ActiveControl = cauta.Length > 0 ? cauta[0] : null;
            };
        }

        static void PregatestePanouImagine(Panel panou, string fisier)
        {
            Image sursa = Imagine(fisier);
            Bitmap fundal = ImagineAcoperire(sursa, panou.Width, panou.Height);
            Bitmap logo = Logo(54);

            panou.BackgroundImage = fundal;

            // peste imagine desenam un gradient inchis cu logo-ul si numele salonului
            panou.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                Rectangle jos = new Rectangle(0, panou.Height - 170, panou.Width, 170);

                // pensula putin mai mare decat zona, ca sa nu apara o linie la margine
                Rectangle pensula = new Rectangle(jos.X, jos.Y - 2, jos.Width, jos.Height + 4);

                using (LinearGradientBrush umbra = new LinearGradientBrush(
                    pensula, Color.FromArgb(0, 20, 16, 14), Color.FromArgb(215, 20, 16, 14), 90f))
                {
                    umbra.WrapMode = WrapMode.TileFlipX;
                    g.FillRectangle(umbra, jos);
                }

                g.DrawImage(logo, 20, panou.Height - 120);

                using (Font f = new Font("Segoe UI Semibold", 13f))
                using (Font f2 = new Font("Segoe UI", 9f))
                {
                    g.DrawString(DenumireSalon, f, Brushes.White, 82, panou.Height - 115);
                    g.DrawString("salon de frumusețe", f2, new SolidBrush(Color.FromArgb(247, 205, 140)), 84, panou.Height - 88);
                }

                using (Pen linie = new Pen(Accent, 3))
                {
                    g.DrawLine(linie, 20, panou.Height - 48, 120, panou.Height - 48);
                }
            };
        }

        static void StilizeazaControale(Control.ControlCollection controale)
        {
            foreach (Control c in controale)
            {
                if (c.Name == "pnlDate")
                {
                    c.BackColor = Card;
                    Rotunjeste(c, 14);
                }
                else if (c.Name == "lblTitlu")
                {
                    c.ForeColor = AccentInchis;
                }
                else if (c.Name == "lblSubtitlu")
                {
                    c.ForeColor = TextSecundar;
                }
                else if (c.Name == "lblMod")
                {
                    c.BackColor = Sidebar;
                    c.ForeColor = Color.FromArgb(247, 205, 140);
                    c.Font = new Font("Segoe UI Semibold", 9f);
                    Rotunjeste(c, 14);
                }
                else if (c is Label && c.Parent != null && c.Parent.Name == "pnlDate")
                {
                    c.ForeColor = TextSecundar;
                    c.Font = new Font("Segoe UI Semibold", 9f);
                }
                else if (c is Button)
                {
                    StilizeazaButon((Button)c);
                }
                else if (c is DataGridView)
                {
                    StilizeazaTabel((DataGridView)c);
                }

                if (c.HasChildren)
                {
                    StilizeazaControale(c.Controls);
                }
            }
        }

        public static void StilizeazaButon(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Font = new Font("Segoe UI Semibold", 10f);
            b.Cursor = Cursors.Hand;
            b.ForeColor = Color.White;

            switch (b.Name)
            {
                case "btnAdauga":
                case "btnSalveaza":
                    b.BackColor = Accent;
                    b.FlatAppearance.MouseOverBackColor = AccentInchis;
                    break;
                case "btnSterge":
                    b.BackColor = Rosu;
                    b.FlatAppearance.MouseOverBackColor = Color.FromArgb(190, 64, 64);
                    break;
                case "btnCurata":
                case "btnAnuleaza":
                    b.BackColor = Color.White;
                    b.ForeColor = Text;
                    b.FlatAppearance.BorderSize = 1;
                    b.FlatAppearance.BorderColor = Color.FromArgb(225, 200, 190);
                    b.FlatAppearance.MouseOverBackColor = RandAlternativ;
                    break;
                default:
                    b.BackColor = Sidebar2;
                    b.FlatAppearance.MouseOverBackColor = Sidebar;
                    break;
            }
        }

        public static void StilizeazaTabel(DataGridView dgv)
        {
            dgv.BackgroundColor = Card;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(240, 225, 218);
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 40;
            dgv.RowTemplate.Height = 32;
            dgv.AllowUserToResizeRows = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Sidebar;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Sidebar;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.ForeColor = Text;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 214, 160);
            dgv.DefaultCellStyle.SelectionForeColor = Text;
            dgv.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = RandAlternativ;

            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            // dupa fiecare incarcare: titluri de coloane mai lizibile si date in format romanesc
            dgv.DataBindingComplete += (s, e) =>
            {
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    DataGridViewColumn col = dgv.Columns[i];
                    string nume = col.DataPropertyName;

                    col.HeaderText = TitluColoana(nume);

                    if (nume.StartsWith("ID_"))
                    {
                        // prima coloana este codul inregistrarii
                        col.HeaderText = i == 0 ? "Nr." : "Nr. " + col.HeaderText.Substring(3).ToLower();
                        col.FillWeight = i == 0 ? 35 : 70;
                    }

                    if (col.ValueType == typeof(DateTime))
                    {
                        // coloanele cu ora (plata, review) pastreaza si ora
                        bool cuOra = nume == "DataPlatii" || nume == "DataReview";
                        col.DefaultCellStyle.Format = cuOra ? "dd.MM.yyyy HH:mm" : "dd.MM.yyyy";
                    }
                    else if (col.ValueType == typeof(TimeSpan))
                    {
                        col.DefaultCellStyle.Format = @"hh\:mm";
                    }
                }
            };
        }

        // "DataInregistrarii" -> "Data Inregistrarii", "ID_Client" -> "ID Client", "Status_Prog" -> "Status"
        static string TitluColoana(string nume)
        {
            if (nume == "Status_Prog")
            {
                return "Status";
            }

            string text = nume.Replace("_", " ").Trim();
            text = Regex.Replace(text, "([a-z])([A-Z])", "$1 $2");

            return text;
        }
    }
}
