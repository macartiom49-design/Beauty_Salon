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
            this.lblSuma = new System.Windows.Forms.Label();
            this.lblMetoda = new System.Windows.Forms.Label();
            this.lblDataPlatii = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbProgramare = new System.Windows.Forms.ComboBox();
            this.txtSuma = new System.Windows.Forms.TextBox();
            this.cmbMetoda = new System.Windows.Forms.ComboBox();
            this.dtpDataPlatii = new System.Windows.Forms.DateTimePicker();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnCurata = new System.Windows.Forms.Button();
            this.lblCauta = new System.Windows.Forms.Label();
            this.txtCauta = new System.Windows.Forms.TextBox();
            this.dgvPlati = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlati)).BeginInit();
            this.SuspendLayout();
            //
            // lblProgramare
            //
            this.lblProgramare.AutoSize = true;
            this.lblProgramare.Location = new System.Drawing.Point(30, 15);
            this.lblProgramare.Name = "lblProgramare";
            this.lblProgramare.Size = new System.Drawing.Size(61, 13);
            this.lblProgramare.TabIndex = 0;
            this.lblProgramare.Text = "Programare";
            //
            // lblSuma
            //
            this.lblSuma.AutoSize = true;
            this.lblSuma.Location = new System.Drawing.Point(550, 15);
            this.lblSuma.Name = "lblSuma";
            this.lblSuma.Size = new System.Drawing.Size(58, 13);
            this.lblSuma.TabIndex = 1;
            this.lblSuma.Text = "Suma (lei)";
            //
            // lblMetoda
            //
            this.lblMetoda.AutoSize = true;
            this.lblMetoda.Location = new System.Drawing.Point(30, 65);
            this.lblMetoda.Name = "lblMetoda";
            this.lblMetoda.Size = new System.Drawing.Size(80, 13);
            this.lblMetoda.TabIndex = 2;
            this.lblMetoda.Text = "Metoda de plata";
            //
            // lblDataPlatii
            //
            this.lblDataPlatii.AutoSize = true;
            this.lblDataPlatii.Location = new System.Drawing.Point(290, 65);
            this.lblDataPlatii.Name = "lblDataPlatii";
            this.lblDataPlatii.Size = new System.Drawing.Size(165, 13);
            this.lblDataPlatii.TabIndex = 3;
            this.lblDataPlatii.Text = "Data platii (bifati daca s-a achitat)";
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(550, 65);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(37, 13);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Status";
            //
            // cmbProgramare
            //
            this.cmbProgramare.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProgramare.FormattingEnabled = true;
            this.cmbProgramare.Location = new System.Drawing.Point(33, 31);
            this.cmbProgramare.Name = "cmbProgramare";
            this.cmbProgramare.Size = new System.Drawing.Size(490, 21);
            this.cmbProgramare.TabIndex = 5;
            this.cmbProgramare.SelectionChangeCommitted += new System.EventHandler(this.cmbProgramare_SelectionChangeCommitted);
            //
            // txtSuma
            //
            this.txtSuma.Location = new System.Drawing.Point(553, 31);
            this.txtSuma.Name = "txtSuma";
            this.txtSuma.Size = new System.Drawing.Size(230, 20);
            this.txtSuma.TabIndex = 6;
            //
            // cmbMetoda
            //
            this.cmbMetoda.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMetoda.FormattingEnabled = true;
            this.cmbMetoda.Location = new System.Drawing.Point(33, 81);
            this.cmbMetoda.Name = "cmbMetoda";
            this.cmbMetoda.Size = new System.Drawing.Size(230, 21);
            this.cmbMetoda.TabIndex = 7;
            //
            // dtpDataPlatii
            //
            this.dtpDataPlatii.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpDataPlatii.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDataPlatii.Location = new System.Drawing.Point(293, 81);
            this.dtpDataPlatii.Name = "dtpDataPlatii";
            this.dtpDataPlatii.ShowCheckBox = true;
            this.dtpDataPlatii.Size = new System.Drawing.Size(230, 20);
            this.dtpDataPlatii.TabIndex = 8;
            //
            // cmbStatus
            //
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(553, 81);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(230, 21);
            this.cmbStatus.TabIndex = 9;
            this.cmbStatus.SelectionChangeCommitted += new System.EventHandler(this.cmbStatus_SelectionChangeCommitted);
            //
            // btnAdauga
            //
            this.btnAdauga.Location = new System.Drawing.Point(33, 125);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(82, 26);
            this.btnAdauga.TabIndex = 10;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            //
            // btnModifica
            //
            this.btnModifica.Location = new System.Drawing.Point(121, 125);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(82, 26);
            this.btnModifica.TabIndex = 11;
            this.btnModifica.Text = "Modifica";
            this.btnModifica.UseVisualStyleBackColor = true;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            //
            // btnSterge
            //
            this.btnSterge.Location = new System.Drawing.Point(209, 125);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(82, 26);
            this.btnSterge.TabIndex = 12;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            //
            // btnCurata
            //
            this.btnCurata.Location = new System.Drawing.Point(297, 125);
            this.btnCurata.Name = "btnCurata";
            this.btnCurata.Size = new System.Drawing.Size(82, 26);
            this.btnCurata.TabIndex = 13;
            this.btnCurata.Text = "Curata";
            this.btnCurata.UseVisualStyleBackColor = true;
            this.btnCurata.Click += new System.EventHandler(this.btnCurata_Click);
            //
            // lblCauta
            //
            this.lblCauta.AutoSize = true;
            this.lblCauta.Location = new System.Drawing.Point(538, 132);
            this.lblCauta.Name = "lblCauta";
            this.lblCauta.Size = new System.Drawing.Size(38, 13);
            this.lblCauta.TabIndex = 14;
            this.lblCauta.Text = "Cauta:";
            //
            // txtCauta
            //
            this.txtCauta.Location = new System.Drawing.Point(582, 129);
            this.txtCauta.Name = "txtCauta";
            this.txtCauta.Size = new System.Drawing.Size(201, 20);
            this.txtCauta.TabIndex = 15;
            this.txtCauta.TextChanged += new System.EventHandler(this.txtCauta_TextChanged);
            //
            // dgvPlati
            //
            this.dgvPlati.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlati.Location = new System.Drawing.Point(1, 165);
            this.dgvPlati.Name = "dgvPlati";
            this.dgvPlati.Size = new System.Drawing.Size(798, 283);
            this.dgvPlati.TabIndex = 16;
            this.dgvPlati.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPlati_CellClick);
            //
            // FormPlata
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvPlati);
            this.Controls.Add(this.txtCauta);
            this.Controls.Add(this.lblCauta);
            this.Controls.Add(this.btnCurata);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.dtpDataPlatii);
            this.Controls.Add(this.cmbMetoda);
            this.Controls.Add(this.txtSuma);
            this.Controls.Add(this.cmbProgramare);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblDataPlatii);
            this.Controls.Add(this.lblMetoda);
            this.Controls.Add(this.lblSuma);
            this.Controls.Add(this.lblProgramare);
            this.Name = "FormPlata";
            this.Text = "Gestionare Plati";
            this.Load += new System.EventHandler(this.FormPlata_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlati)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblProgramare;
        private System.Windows.Forms.Label lblSuma;
        private System.Windows.Forms.Label lblMetoda;
        private System.Windows.Forms.Label lblDataPlatii;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbProgramare;
        private System.Windows.Forms.TextBox txtSuma;
        private System.Windows.Forms.ComboBox cmbMetoda;
        private System.Windows.Forms.DateTimePicker dtpDataPlatii;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnCurata;
        private System.Windows.Forms.Label lblCauta;
        private System.Windows.Forms.TextBox txtCauta;
        private System.Windows.Forms.DataGridView dgvPlati;
    }
}
