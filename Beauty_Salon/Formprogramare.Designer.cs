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
            this.lblSpecialist = new System.Windows.Forms.Label();
            this.lblServiciu = new System.Windows.Forms.Label();
            this.lblData = new System.Windows.Forms.Label();
            this.lblOra = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblObservatii = new System.Windows.Forms.Label();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.cmbSpecialist = new System.Windows.Forms.ComboBox();
            this.cmbServiciu = new System.Windows.Forms.ComboBox();
            this.dtpData = new System.Windows.Forms.DateTimePicker();
            this.dtpOra = new System.Windows.Forms.DateTimePicker();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.txtObservatii = new System.Windows.Forms.TextBox();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnCurata = new System.Windows.Forms.Button();
            this.lblCauta = new System.Windows.Forms.Label();
            this.txtCauta = new System.Windows.Forms.TextBox();
            this.dgvProgramari = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProgramari)).BeginInit();
            this.SuspendLayout();
            //
            // lblClient
            //
            this.lblClient.AutoSize = true;
            this.lblClient.Location = new System.Drawing.Point(30, 15);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(33, 13);
            this.lblClient.TabIndex = 0;
            this.lblClient.Text = "Client";
            //
            // lblSpecialist
            //
            this.lblSpecialist.AutoSize = true;
            this.lblSpecialist.Location = new System.Drawing.Point(290, 15);
            this.lblSpecialist.Name = "lblSpecialist";
            this.lblSpecialist.Size = new System.Drawing.Size(53, 13);
            this.lblSpecialist.TabIndex = 1;
            this.lblSpecialist.Text = "Specialist";
            //
            // lblServiciu
            //
            this.lblServiciu.AutoSize = true;
            this.lblServiciu.Location = new System.Drawing.Point(550, 15);
            this.lblServiciu.Name = "lblServiciu";
            this.lblServiciu.Size = new System.Drawing.Size(45, 13);
            this.lblServiciu.TabIndex = 2;
            this.lblServiciu.Text = "Serviciu";
            //
            // lblData
            //
            this.lblData.AutoSize = true;
            this.lblData.Location = new System.Drawing.Point(30, 65);
            this.lblData.Name = "lblData";
            this.lblData.Size = new System.Drawing.Size(89, 13);
            this.lblData.TabIndex = 3;
            this.lblData.Text = "Data programarii";
            //
            // lblOra
            //
            this.lblOra.AutoSize = true;
            this.lblOra.Location = new System.Drawing.Point(290, 65);
            this.lblOra.Name = "lblOra";
            this.lblOra.Size = new System.Drawing.Size(24, 13);
            this.lblOra.TabIndex = 4;
            this.lblOra.Text = "Ora";
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(550, 65);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(37, 13);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Status";
            //
            // lblObservatii
            //
            this.lblObservatii.AutoSize = true;
            this.lblObservatii.Location = new System.Drawing.Point(30, 115);
            this.lblObservatii.Name = "lblObservatii";
            this.lblObservatii.Size = new System.Drawing.Size(55, 13);
            this.lblObservatii.TabIndex = 6;
            this.lblObservatii.Text = "Observatii";
            //
            // cmbClient
            //
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClient.FormattingEnabled = true;
            this.cmbClient.Location = new System.Drawing.Point(33, 31);
            this.cmbClient.Name = "cmbClient";
            this.cmbClient.Size = new System.Drawing.Size(230, 21);
            this.cmbClient.TabIndex = 7;
            //
            // cmbSpecialist
            //
            this.cmbSpecialist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpecialist.FormattingEnabled = true;
            this.cmbSpecialist.Location = new System.Drawing.Point(293, 31);
            this.cmbSpecialist.Name = "cmbSpecialist";
            this.cmbSpecialist.Size = new System.Drawing.Size(230, 21);
            this.cmbSpecialist.TabIndex = 8;
            //
            // cmbServiciu
            //
            this.cmbServiciu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbServiciu.FormattingEnabled = true;
            this.cmbServiciu.Location = new System.Drawing.Point(553, 31);
            this.cmbServiciu.Name = "cmbServiciu";
            this.cmbServiciu.Size = new System.Drawing.Size(230, 21);
            this.cmbServiciu.TabIndex = 9;
            //
            // dtpData
            //
            this.dtpData.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpData.Location = new System.Drawing.Point(33, 81);
            this.dtpData.Name = "dtpData";
            this.dtpData.Size = new System.Drawing.Size(230, 20);
            this.dtpData.TabIndex = 10;
            //
            // dtpOra
            //
            this.dtpOra.CustomFormat = "HH:mm";
            this.dtpOra.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpOra.Location = new System.Drawing.Point(293, 81);
            this.dtpOra.Name = "dtpOra";
            this.dtpOra.ShowUpDown = true;
            this.dtpOra.Size = new System.Drawing.Size(120, 20);
            this.dtpOra.TabIndex = 11;
            //
            // cmbStatus
            //
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(553, 81);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(230, 21);
            this.cmbStatus.TabIndex = 12;
            //
            // txtObservatii
            //
            this.txtObservatii.Location = new System.Drawing.Point(33, 131);
            this.txtObservatii.Multiline = true;
            this.txtObservatii.Name = "txtObservatii";
            this.txtObservatii.Size = new System.Drawing.Size(750, 50);
            this.txtObservatii.TabIndex = 13;
            //
            // btnAdauga
            //
            this.btnAdauga.Location = new System.Drawing.Point(33, 195);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(82, 26);
            this.btnAdauga.TabIndex = 14;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            //
            // btnModifica
            //
            this.btnModifica.Location = new System.Drawing.Point(121, 195);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(82, 26);
            this.btnModifica.TabIndex = 15;
            this.btnModifica.Text = "Modifica";
            this.btnModifica.UseVisualStyleBackColor = true;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            //
            // btnSterge
            //
            this.btnSterge.Location = new System.Drawing.Point(209, 195);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(82, 26);
            this.btnSterge.TabIndex = 16;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            //
            // btnCurata
            //
            this.btnCurata.Location = new System.Drawing.Point(297, 195);
            this.btnCurata.Name = "btnCurata";
            this.btnCurata.Size = new System.Drawing.Size(82, 26);
            this.btnCurata.TabIndex = 17;
            this.btnCurata.Text = "Curata";
            this.btnCurata.UseVisualStyleBackColor = true;
            this.btnCurata.Click += new System.EventHandler(this.btnCurata_Click);
            //
            // lblCauta
            //
            this.lblCauta.AutoSize = true;
            this.lblCauta.Location = new System.Drawing.Point(538, 202);
            this.lblCauta.Name = "lblCauta";
            this.lblCauta.Size = new System.Drawing.Size(38, 13);
            this.lblCauta.TabIndex = 18;
            this.lblCauta.Text = "Cauta:";
            //
            // txtCauta
            //
            this.txtCauta.Location = new System.Drawing.Point(582, 199);
            this.txtCauta.Name = "txtCauta";
            this.txtCauta.Size = new System.Drawing.Size(201, 20);
            this.txtCauta.TabIndex = 19;
            this.txtCauta.TextChanged += new System.EventHandler(this.txtCauta_TextChanged);
            //
            // dgvProgramari
            //
            this.dgvProgramari.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProgramari.Location = new System.Drawing.Point(1, 235);
            this.dgvProgramari.Name = "dgvProgramari";
            this.dgvProgramari.Size = new System.Drawing.Size(798, 263);
            this.dgvProgramari.TabIndex = 20;
            this.dgvProgramari.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProgramari_CellClick);
            //
            // Formprogramare
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.dgvProgramari);
            this.Controls.Add(this.txtCauta);
            this.Controls.Add(this.lblCauta);
            this.Controls.Add(this.btnCurata);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.txtObservatii);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.dtpOra);
            this.Controls.Add(this.dtpData);
            this.Controls.Add(this.cmbServiciu);
            this.Controls.Add(this.cmbSpecialist);
            this.Controls.Add(this.cmbClient);
            this.Controls.Add(this.lblObservatii);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblOra);
            this.Controls.Add(this.lblData);
            this.Controls.Add(this.lblServiciu);
            this.Controls.Add(this.lblSpecialist);
            this.Controls.Add(this.lblClient);
            this.Name = "Formprogramare";
            this.Text = "Gestionare Programari";
            this.Load += new System.EventHandler(this.Formprogramare_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProgramari)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Label lblSpecialist;
        private System.Windows.Forms.Label lblServiciu;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.Label lblOra;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblObservatii;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.ComboBox cmbSpecialist;
        private System.Windows.Forms.ComboBox cmbServiciu;
        private System.Windows.Forms.DateTimePicker dtpData;
        private System.Windows.Forms.DateTimePicker dtpOra;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.TextBox txtObservatii;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnCurata;
        private System.Windows.Forms.Label lblCauta;
        private System.Windows.Forms.TextBox txtCauta;
        private System.Windows.Forms.DataGridView dgvProgramari;
    }
}
