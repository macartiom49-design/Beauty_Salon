namespace Beauty_Salon
{
    partial class FormPlata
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
            this.lblProgramare = new System.Windows.Forms.Label();
            this.cmbProgramare = new System.Windows.Forms.ComboBox();
            this.lblSuma = new System.Windows.Forms.Label();
            this.txtSuma = new System.Windows.Forms.TextBox();
            this.lblMetoda = new System.Windows.Forms.Label();
            this.cmbMetoda = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblDataPlatii = new System.Windows.Forms.Label();
            this.dtpDataPlatii = new System.Windows.Forms.DateTimePicker();
            this.pnlDate = new System.Windows.Forms.Panel();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnCurata = new System.Windows.Forms.Button();
            this.lblCauta = new System.Windows.Forms.Label();
            this.txtCauta = new System.Windows.Forms.TextBox();
            this.dgvPlati = new System.Windows.Forms.DataGridView();
            this.pnlImagine = new System.Windows.Forms.Panel();
            this.lblTitlu = new System.Windows.Forms.Label();
            this.lblSubtitlu = new System.Windows.Forms.Label();
            this.lblMod = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlati)).BeginInit();
            this.pnlDate.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblProgramare
            // 
            this.lblProgramare.AutoSize = true;
            this.lblProgramare.Location = new System.Drawing.Point(20, 14);
            this.lblProgramare.Name = "lblProgramare";
            this.lblProgramare.TabIndex = 1;
            this.lblProgramare.Text = "Programare";
            // 
            // cmbProgramare
            // 
            this.cmbProgramare.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProgramare.FormattingEnabled = true;
            this.cmbProgramare.SelectionChangeCommitted += new System.EventHandler(this.cmbProgramare_SelectionChangeCommitted);
            this.cmbProgramare.Location = new System.Drawing.Point(20, 36);
            this.cmbProgramare.Name = "cmbProgramare";
            this.cmbProgramare.Size = new System.Drawing.Size(545, 25);
            this.cmbProgramare.TabIndex = 2;
            // 
            // lblSuma
            // 
            this.lblSuma.AutoSize = true;
            this.lblSuma.Location = new System.Drawing.Point(590, 14);
            this.lblSuma.Name = "lblSuma";
            this.lblSuma.TabIndex = 3;
            this.lblSuma.Text = "Sumă (lei)";
            // 
            // txtSuma
            // 
            this.txtSuma.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSuma.Location = new System.Drawing.Point(590, 36);
            this.txtSuma.Name = "txtSuma";
            this.txtSuma.Size = new System.Drawing.Size(260, 25);
            this.txtSuma.TabIndex = 4;
            // 
            // lblMetoda
            // 
            this.lblMetoda.AutoSize = true;
            this.lblMetoda.Location = new System.Drawing.Point(20, 80);
            this.lblMetoda.Name = "lblMetoda";
            this.lblMetoda.TabIndex = 5;
            this.lblMetoda.Text = "Metoda de plată";
            // 
            // cmbMetoda
            // 
            this.cmbMetoda.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMetoda.FormattingEnabled = true;
            this.cmbMetoda.Location = new System.Drawing.Point(20, 102);
            this.cmbMetoda.Name = "cmbMetoda";
            this.cmbMetoda.Size = new System.Drawing.Size(260, 25);
            this.cmbMetoda.TabIndex = 6;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(305, 80);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "Status plată";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.SelectionChangeCommitted += new System.EventHandler(this.cmbStatus_SelectionChangeCommitted);
            this.cmbStatus.Location = new System.Drawing.Point(305, 102);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(260, 25);
            this.cmbStatus.TabIndex = 8;
            // 
            // lblDataPlatii
            // 
            this.lblDataPlatii.AutoSize = true;
            this.lblDataPlatii.Location = new System.Drawing.Point(590, 80);
            this.lblDataPlatii.Name = "lblDataPlatii";
            this.lblDataPlatii.TabIndex = 9;
            this.lblDataPlatii.Text = "Data plății";
            // 
            // dtpDataPlatii
            // 
            this.dtpDataPlatii.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpDataPlatii.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDataPlatii.ShowCheckBox = true;
            this.dtpDataPlatii.Location = new System.Drawing.Point(590, 102);
            this.dtpDataPlatii.Name = "dtpDataPlatii";
            this.dtpDataPlatii.Size = new System.Drawing.Size(260, 25);
            this.dtpDataPlatii.TabIndex = 10;
            // 
            // btnAdauga
            // 
            this.btnAdauga.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdauga.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdauga.Location = new System.Drawing.Point(280, 263);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(110, 38);
            this.btnAdauga.TabIndex = 11;
            this.btnAdauga.Text = "Adaugă";
            this.btnAdauga.UseVisualStyleBackColor = false;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnModifica
            // 
            this.btnModifica.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModifica.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifica.Location = new System.Drawing.Point(400, 263);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(110, 38);
            this.btnModifica.TabIndex = 12;
            this.btnModifica.Text = "Modifică";
            this.btnModifica.UseVisualStyleBackColor = false;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSterge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSterge.Location = new System.Drawing.Point(520, 263);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(110, 38);
            this.btnSterge.TabIndex = 13;
            this.btnSterge.Text = "Șterge";
            this.btnSterge.UseVisualStyleBackColor = false;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // btnCurata
            // 
            this.btnCurata.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCurata.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCurata.Location = new System.Drawing.Point(640, 263);
            this.btnCurata.Name = "btnCurata";
            this.btnCurata.Size = new System.Drawing.Size(110, 38);
            this.btnCurata.TabIndex = 14;
            this.btnCurata.Text = "Curăță";
            this.btnCurata.UseVisualStyleBackColor = false;
            this.btnCurata.Click += new System.EventHandler(this.btnCurata_Click);
            // 
            // lblCauta
            // 
            this.lblCauta.AutoSize = true;
            this.lblCauta.Location = new System.Drawing.Point(838, 272);
            this.lblCauta.Name = "lblCauta";
            this.lblCauta.TabIndex = 15;
            this.lblCauta.Text = "Caută:";
            // 
            // txtCauta
            // 
            this.txtCauta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCauta.Location = new System.Drawing.Point(895, 269);
            this.txtCauta.Name = "txtCauta";
            this.txtCauta.Size = new System.Drawing.Size(255, 25);
            this.txtCauta.TabIndex = 16;
            this.txtCauta.TextChanged += new System.EventHandler(this.txtCauta_TextChanged);
            // 
            // dgvPlati
            // 
            this.dgvPlati.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlati.Location = new System.Drawing.Point(280, 319);
            this.dgvPlati.Name = "dgvPlati";
            this.dgvPlati.Size = new System.Drawing.Size(870, 379);
            this.dgvPlati.TabIndex = 17;
            this.dgvPlati.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPlati_CellClick);
            // 
            // pnlDate
            // 
            this.pnlDate.Controls.Add(this.lblProgramare);
            this.pnlDate.Controls.Add(this.cmbProgramare);
            this.pnlDate.Controls.Add(this.lblSuma);
            this.pnlDate.Controls.Add(this.txtSuma);
            this.pnlDate.Controls.Add(this.lblMetoda);
            this.pnlDate.Controls.Add(this.cmbMetoda);
            this.pnlDate.Controls.Add(this.lblStatus);
            this.pnlDate.Controls.Add(this.cmbStatus);
            this.pnlDate.Controls.Add(this.lblDataPlatii);
            this.pnlDate.Controls.Add(this.dtpDataPlatii);
            this.pnlDate.Location = new System.Drawing.Point(280, 100);
            this.pnlDate.Name = "pnlDate";
            this.pnlDate.Size = new System.Drawing.Size(870, 147);
            this.pnlDate.TabIndex = 0;
            // 
            // pnlImagine
            // 
            this.pnlImagine.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlImagine.Location = new System.Drawing.Point(0, 0);
            this.pnlImagine.Name = "pnlImagine";
            this.pnlImagine.Size = new System.Drawing.Size(250, 720);
            this.pnlImagine.TabIndex = 18;
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitlu.Location = new System.Drawing.Point(274, 14);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.TabIndex = 19;
            this.lblTitlu.Text = "Plăți";
            // 
            // lblSubtitlu
            // 
            this.lblSubtitlu.AutoSize = true;
            this.lblSubtitlu.Location = new System.Drawing.Point(280, 64);
            this.lblSubtitlu.Name = "lblSubtitlu";
            this.lblSubtitlu.TabIndex = 20;
            this.lblSubtitlu.Text = "Evidența plăților pentru programări";
            // 
            // lblMod
            // 
            this.lblMod.Location = new System.Drawing.Point(900, 28);
            this.lblMod.Name = "lblMod";
            this.lblMod.Size = new System.Drawing.Size(250, 30);
            this.lblMod.TabIndex = 21;
            this.lblMod.Text = "Mod vizitator: doar vizualizare";
            this.lblMod.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMod.Visible = false;
            // 
            // FormPlata
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.dgvPlati);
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
            this.Name = "FormPlata";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Plăți";
            this.Load += new System.EventHandler(this.FormPlata_Load);
            this.pnlDate.ResumeLayout(false);
            this.pnlDate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlati)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblProgramare;
        private System.Windows.Forms.ComboBox cmbProgramare;
        private System.Windows.Forms.Label lblSuma;
        private System.Windows.Forms.TextBox txtSuma;
        private System.Windows.Forms.Label lblMetoda;
        private System.Windows.Forms.ComboBox cmbMetoda;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblDataPlatii;
        private System.Windows.Forms.DateTimePicker dtpDataPlatii;
        private System.Windows.Forms.Panel pnlDate;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnCurata;
        private System.Windows.Forms.Label lblCauta;
        private System.Windows.Forms.TextBox txtCauta;
        private System.Windows.Forms.DataGridView dgvPlati;
        private System.Windows.Forms.Panel pnlImagine;
        private System.Windows.Forms.Label lblTitlu;
        private System.Windows.Forms.Label lblSubtitlu;
        private System.Windows.Forms.Label lblMod;
    }
}
