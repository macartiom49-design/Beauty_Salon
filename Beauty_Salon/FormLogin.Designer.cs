namespace Beauty_Salon
{
    partial class FormLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlImagine = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblSalon = new System.Windows.Forms.Label();
            this.lblBunVenit = new System.Windows.Forms.Label();
            this.lblUtilizator = new System.Windows.Forms.Label();
            this.txtUtilizator = new System.Windows.Forms.TextBox();
            this.lblParola = new System.Windows.Forms.Label();
            this.txtParola = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblSau = new System.Windows.Forms.Label();
            this.btnVizitator = new System.Windows.Forms.Button();
            this.lblEroare = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            //
            // pnlImagine
            //
            this.pnlImagine.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlImagine.Location = new System.Drawing.Point(0, 0);
            this.pnlImagine.Name = "pnlImagine";
            this.pnlImagine.Size = new System.Drawing.Size(360, 520);
            this.pnlImagine.TabIndex = 0;
            //
            // picLogo
            //
            this.picLogo.Location = new System.Drawing.Point(400, 34);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(64, 64);
            this.picLogo.TabIndex = 1;
            this.picLogo.TabStop = false;
            //
            // lblSalon
            //
            this.lblSalon.AutoSize = true;
            this.lblSalon.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this.lblSalon.Location = new System.Drawing.Point(474, 38);
            this.lblSalon.Name = "lblSalon";
            this.lblSalon.TabIndex = 2;
            this.lblSalon.Text = "Beauty Salon";
            //
            // lblBunVenit
            //
            this.lblBunVenit.Location = new System.Drawing.Point(400, 116);
            this.lblBunVenit.Name = "lblBunVenit";
            this.lblBunVenit.Size = new System.Drawing.Size(360, 44);
            this.lblBunVenit.TabIndex = 3;
            this.lblBunVenit.Text = "Administratorul se conectează cu utilizator și parolă.\r\nVizitatorii pot doar să vadă datele salonului.";
            //
            // lblUtilizator
            //
            this.lblUtilizator.AutoSize = true;
            this.lblUtilizator.Location = new System.Drawing.Point(400, 176);
            this.lblUtilizator.Name = "lblUtilizator";
            this.lblUtilizator.TabIndex = 4;
            this.lblUtilizator.Text = "Utilizator";
            //
            // txtUtilizator
            //
            this.txtUtilizator.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUtilizator.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtUtilizator.Location = new System.Drawing.Point(400, 198);
            this.txtUtilizator.Name = "txtUtilizator";
            this.txtUtilizator.Size = new System.Drawing.Size(360, 29);
            this.txtUtilizator.TabIndex = 5;
            //
            // lblParola
            //
            this.lblParola.AutoSize = true;
            this.lblParola.Location = new System.Drawing.Point(400, 242);
            this.lblParola.Name = "lblParola";
            this.lblParola.TabIndex = 6;
            this.lblParola.Text = "Parolă";
            //
            // txtParola
            //
            this.txtParola.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtParola.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtParola.Location = new System.Drawing.Point(400, 264);
            this.txtParola.Name = "txtParola";
            this.txtParola.Size = new System.Drawing.Size(360, 29);
            this.txtParola.TabIndex = 7;
            this.txtParola.UseSystemPasswordChar = true;
            //
            // btnLogin
            //
            this.btnLogin.Location = new System.Drawing.Point(400, 322);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(360, 44);
            this.btnLogin.TabIndex = 8;
            this.btnLogin.Text = "Autentificare administrator";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            //
            // lblSau
            //
            this.lblSau.Location = new System.Drawing.Point(400, 376);
            this.lblSau.Name = "lblSau";
            this.lblSau.Size = new System.Drawing.Size(360, 22);
            this.lblSau.TabIndex = 9;
            this.lblSau.Text = "— sau —";
            this.lblSau.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnVizitator
            //
            this.btnVizitator.Location = new System.Drawing.Point(400, 406);
            this.btnVizitator.Name = "btnVizitator";
            this.btnVizitator.Size = new System.Drawing.Size(360, 44);
            this.btnVizitator.TabIndex = 10;
            this.btnVizitator.Text = "Continuă ca vizitator";
            this.btnVizitator.UseVisualStyleBackColor = false;
            this.btnVizitator.Click += new System.EventHandler(this.btnVizitator_Click);
            //
            // lblEroare
            //
            this.lblEroare.Location = new System.Drawing.Point(400, 462);
            this.lblEroare.Name = "lblEroare";
            this.lblEroare.Size = new System.Drawing.Size(360, 40);
            this.lblEroare.TabIndex = 11;
            this.lblEroare.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // FormLogin
            //
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 520);
            this.Controls.Add(this.lblEroare);
            this.Controls.Add(this.btnVizitator);
            this.Controls.Add(this.lblSau);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtParola);
            this.Controls.Add(this.lblParola);
            this.Controls.Add(this.txtUtilizator);
            this.Controls.Add(this.lblUtilizator);
            this.Controls.Add(this.lblBunVenit);
            this.Controls.Add(this.lblSalon);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.pnlImagine);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Autentificare";
            this.Load += new System.EventHandler(this.FormLogin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlImagine;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblSalon;
        private System.Windows.Forms.Label lblBunVenit;
        private System.Windows.Forms.Label lblUtilizator;
        private System.Windows.Forms.TextBox txtUtilizator;
        private System.Windows.Forms.Label lblParola;
        private System.Windows.Forms.TextBox txtParola;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblSau;
        private System.Windows.Forms.Button btnVizitator;
        private System.Windows.Forms.Label lblEroare;
    }
}
