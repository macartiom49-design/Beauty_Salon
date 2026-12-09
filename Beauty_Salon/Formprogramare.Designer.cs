namespace Beauty_Salon
{
    partial class Formprogramare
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
            this.lblClient = new System.Windows.Forms.Label();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.lblSpecialist = new System.Windows.Forms.Label();
            this.cmbSpecialist = new System.Windows.Forms.ComboBox();
            this.lblServiciu = new System.Windows.Forms.Label();
            this.cmbServiciu = new System.Windows.Forms.ComboBox();
            this.lblData = new System.Windows.Forms.Label();
            this.dtpData = new System.Windows.Forms.DateTimePicker();
            this.lblOra = new System.Windows.Forms.Label();
            this.dtpOra = new System.Windows.Forms.DateTimePicker();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblObservatii = new System.Windows.Forms.Label();
            this.txtObservatii = new System.Windows.Forms.TextBox();
            this.pnlDate = new System.Windows.Forms.Panel();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnCurata = new System.Windows.Forms.Button();
            this.lblCauta = new System.Windows.Forms.Label();
            this.txtCauta = new System.Windows.Forms.TextBox();
            this.dgvProgramari = new System.Windows.Forms.DataGridView();
            this.pnlImagine = new System.Windows.Forms.Panel();
            this.lblTitlu = new System.Windows.Forms.Label();
            this.lblSubtitlu = new System.Windows.Forms.Label();
            this.lblMod = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProgramari)).BeginInit();
            this.pnlDate.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblClient
            // 
            this.lblClient.AutoSize = true;
            this.lblClient.Location = new System.Drawing.Point(20, 14);
            this.lblClient.Name = "lblClient";
            this.lblClient.TabIndex = 1;
            this.lblClient.Text = "Client";
            // 
            // cmbClient
            // 
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClient.FormattingEnabled = true;
            this.cmbClient.Location = new System.Drawing.Point(20, 36);
            this.cmbClient.Name = "cmbClient";
            this.cmbClient.Size = new System.Drawing.Size(260, 25);
            this.cmbClient.TabIndex = 2;
            // 
            // lblSpecialist
            // 
            this.lblSpecialist.AutoSize = true;
            this.lblSpecialist.Location = new System.Drawing.Point(305, 14);
            this.lblSpecialist.Name = "lblSpecialist";
            this.lblSpecialist.TabIndex = 3;
            this.lblSpecialist.Text = "Specialist";
            // 
            // cmbSpecialist
            // 
            this.cmbSpecialist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpecialist.FormattingEnabled = true;
            this.cmbSpecialist.Location = new System.Drawing.Point(305, 36);
            this.cmbSpecialist.Name = "cmbSpecialist";
            this.cmbSpecialist.Size = new System.Drawing.Size(260, 25);
            this.cmbSpecialist.TabIndex = 4;
            // 
            // lblServiciu
            // 
            this.lblServiciu.AutoSize = true;
            this.lblServiciu.Location = new System.Drawing.Point(590, 14);
            this.lblServiciu.Name = "lblServiciu";
            this.lblServiciu.TabIndex = 5;
            this.lblServiciu.Text = "Serviciu";
            // 
            // cmbServiciu
            // 
            this.cmbServiciu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbServiciu.FormattingEnabled = true;
            this.cmbServiciu.Location = new System.Drawing.Point(590, 36);
            this.cmbServiciu.Name = "cmbServiciu";
            this.cmbServiciu.Size = new System.Drawing.Size(260, 25);
            this.cmbServiciu.TabIndex = 6;
            // 
            // lblData
            // 
            this.lblData.AutoSize = true;
            this.lblData.Location = new System.Drawing.Point(20, 80);
            this.lblData.Name = "lblData";
            this.lblData.TabIndex = 7;
            this.lblData.Text = "Data programării";
            // 
            // dtpData
            // 
            this.dtpData.CustomFormat = "dd.MM.yyyy";
            this.dtpData.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpData.Location = new System.Drawing.Point(20, 102);
            this.dtpData.Name = "dtpData";
            this.dtpData.Size = new System.Drawing.Size(260, 25);
            this.dtpData.TabIndex = 8;
            // 
            // lblOra
            // 
            this.lblOra.AutoSize = true;
            this.lblOra.Location = new System.Drawing.Point(305, 80);
            this.lblOra.Name = "lblOra";
            this.lblOra.TabIndex = 9;
            this.lblOra.Text = "Ora";
            // 
            // dtpOra
            // 
            this.dtpOra.CustomFormat = "HH:mm";
            this.dtpOra.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpOra.ShowUpDown = true;
            this.dtpOra.Location = new System.Drawing.Point(305, 102);
            this.dtpOra.Name = "dtpOra";
            this.dtpOra.Size = new System.Drawing.Size(260, 25);
            this.dtpOra.TabIndex = 10;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(590, 80);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 11;
            this.lblStatus.Text = "Status";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(590, 102);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(260, 25);
            this.cmbStatus.TabIndex = 12;
            // 
            // lblObservatii
            // 
            this.lblObservatii.AutoSize = true;
            this.lblObservatii.Location = new System.Drawing.Point(20, 146);
            this.lblObservatii.Name = "lblObservatii";
            this.lblObservatii.TabIndex = 13;
            this.lblObservatii.Text = "Observații";
            // 
            // txtObservatii
            // 
            this.txtObservatii.Multiline = true;
            this.txtObservatii.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObservatii.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtObservatii.Location = new System.Drawing.Point(20, 168);
            this.txtObservatii.Name = "txtObservatii";
            this.txtObservatii.Size = new System.Drawing.Size(830, 46);
            this.txtObservatii.TabIndex = 14;
            // 
            // btnAdauga
            // 
            this.btnAdauga.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdauga.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdauga.Location = new System.Drawing.Point(280, 350);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(110, 38);
            this.btnAdauga.TabIndex = 15;
            this.btnAdauga.Text = "Adaugă";
            this.btnAdauga.UseVisualStyleBackColor = false;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnModifica
            // 
            this.btnModifica.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModifica.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifica.Location = new System.Drawing.Point(400, 350);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(110, 38);
            this.btnModifica.TabIndex = 16;
            this.btnModifica.Text = "Modifică";
            this.btnModifica.UseVisualStyleBackColor = false;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSterge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSterge.Location = new System.Drawing.Point(520, 350);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(110, 38);
            this.btnSterge.TabIndex = 17;
            this.btnSterge.Text = "Șterge";
            this.btnSterge.UseVisualStyleBackColor = false;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // btnCurata
            // 
            this.btnCurata.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCurata.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCurata.Location = new System.Drawing.Point(640, 350);
            this.btnCurata.Name = "btnCurata";
            this.btnCurata.Size = new System.Drawing.Size(110, 38);
            this.btnCurata.TabIndex = 18;
            this.btnCurata.Text = "Curăță";
            this.btnCurata.UseVisualStyleBackColor = false;
            this.btnCurata.Click += new System.EventHandler(this.btnCurata_Click);
            // 
            // lblCauta
            // 
            this.lblCauta.AutoSize = true;
            this.lblCauta.Location = new System.Drawing.Point(838, 359);
            this.lblCauta.Name = "lblCauta";
            this.lblCauta.TabIndex = 19;
            this.lblCauta.Text = "Caută:";
            // 
            // txtCauta
            // 
            this.txtCauta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCauta.Location = new System.Drawing.Point(895, 356);
            this.txtCauta.Name = "txtCauta";
            this.txtCauta.Size = new System.Drawing.Size(255, 25);
            this.txtCauta.TabIndex = 20;
            this.txtCauta.TextChanged += new System.EventHandler(this.txtCauta_TextChanged);
            // 
            // dgvProgramari
            // 
            this.dgvProgramari.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProgramari.Location = new System.Drawing.Point(280, 406);
            this.dgvProgramari.Name = "dgvProgramari";
            this.dgvProgramari.Size = new System.Drawing.Size(870, 292);
            this.dgvProgramari.TabIndex = 21;
            this.dgvProgramari.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProgramari_CellClick);
            // 
            // pnlDate
            // 
            this.pnlDate.Controls.Add(this.lblClient);
            this.pnlDate.Controls.Add(this.cmbClient);
            this.pnlDate.Controls.Add(this.lblSpecialist);
            this.pnlDate.Controls.Add(this.cmbSpecialist);
            this.pnlDate.Controls.Add(this.lblServiciu);
            this.pnlDate.Controls.Add(this.cmbServiciu);
            this.pnlDate.Controls.Add(this.lblData);
            this.pnlDate.Controls.Add(this.dtpData);
            this.pnlDate.Controls.Add(this.lblOra);
            this.pnlDate.Controls.Add(this.dtpOra);
            this.pnlDate.Controls.Add(this.lblStatus);
            this.pnlDate.Controls.Add(this.cmbStatus);
            this.pnlDate.Controls.Add(this.lblObservatii);
            this.pnlDate.Controls.Add(this.txtObservatii);
            this.pnlDate.Location = new System.Drawing.Point(280, 100);
            this.pnlDate.Name = "pnlDate";
            this.pnlDate.Size = new System.Drawing.Size(870, 234);
            this.pnlDate.TabIndex = 0;
            // 
            // pnlImagine
            // 
            this.pnlImagine.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlImagine.Location = new System.Drawing.Point(0, 0);
            this.pnlImagine.Name = "pnlImagine";
            this.pnlImagine.Size = new System.Drawing.Size(250, 720);
            this.pnlImagine.TabIndex = 22;
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitlu.Location = new System.Drawing.Point(274, 14);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.TabIndex = 23;
            this.lblTitlu.Text = "Programări";
            // 
            // lblSubtitlu
            // 
            this.lblSubtitlu.AutoSize = true;
            this.lblSubtitlu.Location = new System.Drawing.Point(280, 64);
            this.lblSubtitlu.Name = "lblSubtitlu";
            this.lblSubtitlu.TabIndex = 24;
            this.lblSubtitlu.Text = "Planifică vizitele clienților la specialiști";
            // 
            // lblMod
            // 
            this.lblMod.Location = new System.Drawing.Point(900, 28);
            this.lblMod.Name = "lblMod";
            this.lblMod.Size = new System.Drawing.Size(250, 30);
            this.lblMod.TabIndex = 25;
            this.lblMod.Text = "Mod vizitator: doar vizualizare";
            this.lblMod.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMod.Visible = false;
            // 
            // Formprogramare
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.dgvProgramari);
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
            this.Name = "Formprogramare";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Programări";
            this.Load += new System.EventHandler(this.Formprogramare_Load);
            this.pnlDate.ResumeLayout(false);
            this.pnlDate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProgramari)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.Label lblSpecialist;
        private System.Windows.Forms.ComboBox cmbSpecialist;
        private System.Windows.Forms.Label lblServiciu;
        private System.Windows.Forms.ComboBox cmbServiciu;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.DateTimePicker dtpData;
        private System.Windows.Forms.Label lblOra;
        private System.Windows.Forms.DateTimePicker dtpOra;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblObservatii;
        private System.Windows.Forms.TextBox txtObservatii;
        private System.Windows.Forms.Panel pnlDate;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnCurata;
        private System.Windows.Forms.Label lblCauta;
        private System.Windows.Forms.TextBox txtCauta;
        private System.Windows.Forms.DataGridView dgvProgramari;
        private System.Windows.Forms.Panel pnlImagine;
        private System.Windows.Forms.Label lblTitlu;
        private System.Windows.Forms.Label lblSubtitlu;
        private System.Windows.Forms.Label lblMod;
    }
}
