namespace Beauty_Salon
{
    partial class FormSpecialist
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
            this.lblNume = new System.Windows.Forms.Label();
            this.txtNume = new System.Windows.Forms.TextBox();
            this.lblPrenume = new System.Windows.Forms.Label();
            this.txtPrenume = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblDataAngajarii = new System.Windows.Forms.Label();
            this.dtpDataAngajarii = new System.Windows.Forms.DateTimePicker();
            this.lblActiv = new System.Windows.Forms.Label();
            this.chkActiv = new System.Windows.Forms.CheckBox();
            this.pnlDate = new System.Windows.Forms.Panel();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnCurata = new System.Windows.Forms.Button();
            this.lblCauta = new System.Windows.Forms.Label();
            this.txtCauta = new System.Windows.Forms.TextBox();
            this.dgvSpecialisti = new System.Windows.Forms.DataGridView();
            this.pnlImagine = new System.Windows.Forms.Panel();
            this.lblTitlu = new System.Windows.Forms.Label();
            this.lblSubtitlu = new System.Windows.Forms.Label();
            this.lblMod = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpecialisti)).BeginInit();
            this.pnlDate.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblNume
            // 
            this.lblNume.AutoSize = true;
            this.lblNume.Location = new System.Drawing.Point(20, 14);
            this.lblNume.Name = "lblNume";
            this.lblNume.TabIndex = 1;
            this.lblNume.Text = "Nume";
            // 
            // txtNume
            // 
            this.txtNume.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNume.Location = new System.Drawing.Point(20, 36);
            this.txtNume.Name = "txtNume";
            this.txtNume.Size = new System.Drawing.Size(260, 25);
            this.txtNume.TabIndex = 2;
            // 
            // lblPrenume
            // 
            this.lblPrenume.AutoSize = true;
            this.lblPrenume.Location = new System.Drawing.Point(305, 14);
            this.lblPrenume.Name = "lblPrenume";
            this.lblPrenume.TabIndex = 3;
            this.lblPrenume.Text = "Prenume";
            // 
            // txtPrenume
            // 
            this.txtPrenume.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrenume.Location = new System.Drawing.Point(305, 36);
            this.txtPrenume.Name = "txtPrenume";
            this.txtPrenume.Size = new System.Drawing.Size(260, 25);
            this.txtPrenume.TabIndex = 4;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(590, 14);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.TabIndex = 5;
            this.lblTelefon.Text = "Telefon";
            // 
            // txtTelefon
            // 
            this.txtTelefon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelefon.Location = new System.Drawing.Point(590, 36);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(260, 25);
            this.txtTelefon.TabIndex = 6;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(20, 80);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 7;
            this.lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Location = new System.Drawing.Point(20, 102);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(260, 25);
            this.txtEmail.TabIndex = 8;
            // 
            // lblDataAngajarii
            // 
            this.lblDataAngajarii.AutoSize = true;
            this.lblDataAngajarii.Location = new System.Drawing.Point(305, 80);
            this.lblDataAngajarii.Name = "lblDataAngajarii";
            this.lblDataAngajarii.TabIndex = 9;
            this.lblDataAngajarii.Text = "Data angajării";
            // 
            // dtpDataAngajarii
            // 
            this.dtpDataAngajarii.CustomFormat = "dd.MM.yyyy";
            this.dtpDataAngajarii.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDataAngajarii.Location = new System.Drawing.Point(305, 102);
            this.dtpDataAngajarii.Name = "dtpDataAngajarii";
            this.dtpDataAngajarii.Size = new System.Drawing.Size(260, 25);
            this.dtpDataAngajarii.TabIndex = 10;
            // 
            // lblActiv
            // 
            this.lblActiv.AutoSize = true;
            this.lblActiv.Location = new System.Drawing.Point(590, 80);
            this.lblActiv.Name = "lblActiv";
            this.lblActiv.TabIndex = 11;
            this.lblActiv.Text = "Stare";
            // 
            // chkActiv
            // 
            this.chkActiv.AutoSize = true;
            this.chkActiv.Checked = true;
            this.chkActiv.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActiv.Text = "Specialist activ";
            this.chkActiv.UseVisualStyleBackColor = true;
            this.chkActiv.Location = new System.Drawing.Point(590, 105);
            this.chkActiv.Name = "chkActiv";
            this.chkActiv.TabIndex = 12;
            // 
            // btnAdauga
            // 
            this.btnAdauga.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdauga.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdauga.Location = new System.Drawing.Point(280, 266);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(110, 38);
            this.btnAdauga.TabIndex = 13;
            this.btnAdauga.Text = "Adaugă";
            this.btnAdauga.UseVisualStyleBackColor = false;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnModifica
            // 
            this.btnModifica.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModifica.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifica.Location = new System.Drawing.Point(400, 266);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(110, 38);
            this.btnModifica.TabIndex = 14;
            this.btnModifica.Text = "Modifică";
            this.btnModifica.UseVisualStyleBackColor = false;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSterge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSterge.Location = new System.Drawing.Point(520, 266);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(110, 38);
            this.btnSterge.TabIndex = 15;
            this.btnSterge.Text = "Șterge";
            this.btnSterge.UseVisualStyleBackColor = false;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // btnCurata
            // 
            this.btnCurata.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCurata.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCurata.Location = new System.Drawing.Point(640, 266);
            this.btnCurata.Name = "btnCurata";
            this.btnCurata.Size = new System.Drawing.Size(110, 38);
            this.btnCurata.TabIndex = 16;
            this.btnCurata.Text = "Curăță";
            this.btnCurata.UseVisualStyleBackColor = false;
            this.btnCurata.Click += new System.EventHandler(this.btnCurata_Click);
            // 
            // lblCauta
            // 
            this.lblCauta.AutoSize = true;
            this.lblCauta.Location = new System.Drawing.Point(838, 275);
            this.lblCauta.Name = "lblCauta";
            this.lblCauta.TabIndex = 17;
            this.lblCauta.Text = "Caută:";
            // 
            // txtCauta
            // 
            this.txtCauta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCauta.Location = new System.Drawing.Point(895, 272);
            this.txtCauta.Name = "txtCauta";
            this.txtCauta.Size = new System.Drawing.Size(255, 25);
            this.txtCauta.TabIndex = 18;
            this.txtCauta.TextChanged += new System.EventHandler(this.txtCauta_TextChanged);
            // 
            // dgvSpecialisti
            // 
            this.dgvSpecialisti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSpecialisti.Location = new System.Drawing.Point(280, 322);
            this.dgvSpecialisti.Name = "dgvSpecialisti";
            this.dgvSpecialisti.Size = new System.Drawing.Size(870, 376);
            this.dgvSpecialisti.TabIndex = 19;
            this.dgvSpecialisti.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSpecialisti_CellClick);
            // 
            // pnlDate
            // 
            this.pnlDate.Controls.Add(this.lblNume);
            this.pnlDate.Controls.Add(this.txtNume);
            this.pnlDate.Controls.Add(this.lblPrenume);
            this.pnlDate.Controls.Add(this.txtPrenume);
            this.pnlDate.Controls.Add(this.lblTelefon);
            this.pnlDate.Controls.Add(this.txtTelefon);
            this.pnlDate.Controls.Add(this.lblEmail);
            this.pnlDate.Controls.Add(this.txtEmail);
            this.pnlDate.Controls.Add(this.lblDataAngajarii);
            this.pnlDate.Controls.Add(this.dtpDataAngajarii);
            this.pnlDate.Controls.Add(this.lblActiv);
            this.pnlDate.Controls.Add(this.chkActiv);
            this.pnlDate.Location = new System.Drawing.Point(280, 100);
            this.pnlDate.Name = "pnlDate";
            this.pnlDate.Size = new System.Drawing.Size(870, 150);
            this.pnlDate.TabIndex = 0;
            // 
            // pnlImagine
            // 
            this.pnlImagine.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlImagine.Location = new System.Drawing.Point(0, 0);
            this.pnlImagine.Name = "pnlImagine";
            this.pnlImagine.Size = new System.Drawing.Size(250, 720);
            this.pnlImagine.TabIndex = 20;
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitlu.Location = new System.Drawing.Point(274, 14);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.TabIndex = 21;
            this.lblTitlu.Text = "Specialiști";
            // 
            // lblSubtitlu
            // 
            this.lblSubtitlu.AutoSize = true;
            this.lblSubtitlu.Location = new System.Drawing.Point(280, 64);
            this.lblSubtitlu.Name = "lblSubtitlu";
            this.lblSubtitlu.TabIndex = 22;
            this.lblSubtitlu.Text = "Echipa de profesioniști a salonului";
            // 
            // lblMod
            // 
            this.lblMod.Location = new System.Drawing.Point(900, 28);
            this.lblMod.Name = "lblMod";
            this.lblMod.Size = new System.Drawing.Size(250, 30);
            this.lblMod.TabIndex = 23;
            this.lblMod.Text = "Mod vizitator: doar vizualizare";
            this.lblMod.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMod.Visible = false;
            // 
            // FormSpecialist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.dgvSpecialisti);
            this.Controls.Add(this.txtCauta);
            this.Controls.Add(this.lblCauta);
            this.Controls.Add(this.btnCurata);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.pnlDate);
            this.Controls.Add(this.lblMod);
            this.Controls.Add(this.lblSubtitlu);
            this.Controls.Add(this.lblTitlu);
            this.Controls.Add(this.pnlImagine);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormSpecialist";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Specialiști";
            this.Load += new System.EventHandler(this.FormSpecialist_Load);
            this.pnlDate.ResumeLayout(false);
            this.pnlDate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpecialisti)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.Label lblPrenume;
        private System.Windows.Forms.TextBox txtPrenume;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblDataAngajarii;
        private System.Windows.Forms.DateTimePicker dtpDataAngajarii;
        private System.Windows.Forms.Label lblActiv;
        private System.Windows.Forms.CheckBox chkActiv;
        private System.Windows.Forms.Panel pnlDate;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnCurata;
        private System.Windows.Forms.Label lblCauta;
        private System.Windows.Forms.TextBox txtCauta;
        private System.Windows.Forms.DataGridView dgvSpecialisti;
        private System.Windows.Forms.Panel pnlImagine;
        private System.Windows.Forms.Label lblTitlu;
        private System.Windows.Forms.Label lblSubtitlu;
        private System.Windows.Forms.Label lblMod;
    }
}
