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
            this.lblPrenume = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblDataAngajarii = new System.Windows.Forms.Label();
            this.txtPrenume = new System.Windows.Forms.TextBox();
            this.txtNume = new System.Windows.Forms.TextBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.dtpDataAngajarii = new System.Windows.Forms.DateTimePicker();
            this.chkActiv = new System.Windows.Forms.CheckBox();
            this.dgvSpecialisti = new System.Windows.Forms.DataGridView();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnCurata = new System.Windows.Forms.Button();
            this.lblCauta = new System.Windows.Forms.Label();
            this.txtCauta = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpecialisti)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNume
            // 
            this.lblNume.AutoSize = true;
            this.lblNume.Location = new System.Drawing.Point(48, 11);
            this.lblNume.Name = "lblNume";
            this.lblNume.Size = new System.Drawing.Size(35, 13);
            this.lblNume.TabIndex = 0;
            this.lblNume.Text = "Nume";
            // 
            // lblPrenume
            // 
            this.lblPrenume.AutoSize = true;
            this.lblPrenume.Location = new System.Drawing.Point(523, 26);
            this.lblPrenume.Name = "lblPrenume";
            this.lblPrenume.Size = new System.Drawing.Size(49, 13);
            this.lblPrenume.TabIndex = 1;
            this.lblPrenume.Text = "Prenume";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(523, 92);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(32, 13);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "Email";
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(48, 92);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(43, 13);
            this.lblTelefon.TabIndex = 2;
            this.lblTelefon.Text = "Telefon";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(523, 168);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(31, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Activ";
            // 
            // lblDataAngajarii
            // 
            this.lblDataAngajarii.AutoSize = true;
            this.lblDataAngajarii.Location = new System.Drawing.Point(48, 168);
            this.lblDataAngajarii.Name = "lblDataAngajarii";
            this.lblDataAngajarii.Size = new System.Drawing.Size(73, 13);
            this.lblDataAngajarii.TabIndex = 4;
            this.lblDataAngajarii.Text = "Data Angajarii";
            // 
            // txtPrenume
            // 
            this.txtPrenume.Location = new System.Drawing.Point(525, 48);
            this.txtPrenume.Name = "txtPrenume";
            this.txtPrenume.Size = new System.Drawing.Size(242, 20);
            this.txtPrenume.TabIndex = 6;
            // 
            // txtNume
            // 
            this.txtNume.Location = new System.Drawing.Point(51, 48);
            this.txtNume.Name = "txtNume";
            this.txtNume.Size = new System.Drawing.Size(242, 20);
            this.txtNume.TabIndex = 7;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(52, 118);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(242, 20);
            this.txtTelefon.TabIndex = 9;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(526, 118);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(242, 20);
            this.txtEmail.TabIndex = 8;
            // 
            // dtpDataAngajarii
            // 
            this.dtpDataAngajarii.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataAngajarii.Location = new System.Drawing.Point(50, 196);
            this.dtpDataAngajarii.Name = "dtpDataAngajarii";
            this.dtpDataAngajarii.Size = new System.Drawing.Size(243, 20);
            this.dtpDataAngajarii.TabIndex = 10;
            this.dtpDataAngajarii.Value = new System.DateTime(2026, 11, 16, 20, 8, 29, 0);
            // 
            // chkActiv
            // 
            this.chkActiv.AutoSize = true;
            this.chkActiv.Checked = true;
            this.chkActiv.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActiv.Location = new System.Drawing.Point(526, 196);
            this.chkActiv.Name = "chkActiv";
            this.chkActiv.Size = new System.Drawing.Size(40, 17);
            this.chkActiv.TabIndex = 11;
            this.chkActiv.Text = "Da";
            this.chkActiv.UseVisualStyleBackColor = true;
            // 
            // dgvSpecialisti
            // 
            this.dgvSpecialisti.AllowUserToAddRows = false;
            this.dgvSpecialisti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSpecialisti.Location = new System.Drawing.Point(1, 275);
            this.dgvSpecialisti.MultiSelect = false;
            this.dgvSpecialisti.Name = "dgvSpecialisti";
            this.dgvSpecialisti.ReadOnly = true;
            this.dgvSpecialisti.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSpecialisti.Size = new System.Drawing.Size(797, 170);
            this.dgvSpecialisti.TabIndex = 12;
            this.dgvSpecialisti.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSpecialisti_CellClick);
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(52, 235);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(102, 34);
            this.btnAdauga.TabIndex = 13;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.Location = new System.Drawing.Point(160, 235);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(102, 34);
            this.btnSterge.TabIndex = 14;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // btnModifica
            // 
            this.btnModifica.Location = new System.Drawing.Point(268, 235);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(102, 34);
            this.btnModifica.TabIndex = 15;
            this.btnModifica.Text = "Modifica";
            this.btnModifica.UseVisualStyleBackColor = true;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            // 
            // btnCurata
            // 
            this.btnCurata.Location = new System.Drawing.Point(376, 235);
            this.btnCurata.Name = "btnCurata";
            this.btnCurata.Size = new System.Drawing.Size(102, 34);
            this.btnCurata.TabIndex = 16;
            this.btnCurata.Text = "Curata";
            this.btnCurata.UseVisualStyleBackColor = true;
            this.btnCurata.Click += new System.EventHandler(this.btnCurata_Click);
            //
            // lblCauta
            //
            this.lblCauta.AutoSize = true;
            this.lblCauta.Location = new System.Drawing.Point(523, 245);
            this.lblCauta.Name = "lblCauta";
            this.lblCauta.Size = new System.Drawing.Size(38, 13);
            this.lblCauta.TabIndex = 17;
            this.lblCauta.Text = "Cauta:";
            //
            // txtCauta
            //
            this.txtCauta.Location = new System.Drawing.Point(567, 242);
            this.txtCauta.Name = "txtCauta";
            this.txtCauta.Size = new System.Drawing.Size(201, 20);
            this.txtCauta.TabIndex = 18;
            this.txtCauta.TextChanged += new System.EventHandler(this.txtCauta_TextChanged);
            //
            // FormSpecialist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtCauta);
            this.Controls.Add(this.lblCauta);
            this.Controls.Add(this.btnCurata);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.dgvSpecialisti);
            this.Controls.Add(this.chkActiv);
            this.Controls.Add(this.dtpDataAngajarii);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtNume);
            this.Controls.Add(this.txtPrenume);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblDataAngajarii);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.lblPrenume);
            this.Controls.Add(this.lblNume);
            this.Name = "FormSpecialist";
            this.Text = "FormSpecialist";
            this.Load += new System.EventHandler(this.FormSpecialist_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpecialisti)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.Label lblPrenume;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblDataAngajarii;
        private System.Windows.Forms.TextBox txtPrenume;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.DateTimePicker dtpDataAngajarii;
        private System.Windows.Forms.CheckBox chkActiv;
        private System.Windows.Forms.DataGridView dgvSpecialisti;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnCurata;
        private System.Windows.Forms.Label lblCauta;
        private System.Windows.Forms.TextBox txtCauta;
    }
}