namespace Beauty_Salon
{
    partial class FormServiciu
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
            this.lblDenumire = new System.Windows.Forms.Label();
            this.lblDescriere = new System.Windows.Forms.Label();
            this.lblPret = new System.Windows.Forms.Label();
            this.lblDurata = new System.Windows.Forms.Label();
            this.lblActiv = new System.Windows.Forms.Label();
            this.txtDescriere = new System.Windows.Forms.TextBox();
            this.txtDenumire = new System.Windows.Forms.TextBox();
            this.txtPret = new System.Windows.Forms.TextBox();
            this.nudDurata = new System.Windows.Forms.NumericUpDown();
            this.chkActiv = new System.Windows.Forms.CheckBox();
            this.dgvServicii = new System.Windows.Forms.DataGridView();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnCurata = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.lblCauta = new System.Windows.Forms.Label();
            this.txtCauta = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudDurata)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicii)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDenumire
            // 
            this.lblDenumire.AutoSize = true;
            this.lblDenumire.Location = new System.Drawing.Point(87, 76);
            this.lblDenumire.Name = "lblDenumire";
            this.lblDenumire.Size = new System.Drawing.Size(52, 13);
            this.lblDenumire.TabIndex = 0;
            this.lblDenumire.Text = "Denumire";
            // 
            // lblDescriere
            // 
            this.lblDescriere.AutoSize = true;
            this.lblDescriere.Location = new System.Drawing.Point(447, 76);
            this.lblDescriere.Name = "lblDescriere";
            this.lblDescriere.Size = new System.Drawing.Size(52, 13);
            this.lblDescriere.TabIndex = 1;
            this.lblDescriere.Text = "Descriere";
            // 
            // lblPret
            // 
            this.lblPret.AutoSize = true;
            this.lblPret.Location = new System.Drawing.Point(87, 129);
            this.lblPret.Name = "lblPret";
            this.lblPret.Size = new System.Drawing.Size(26, 13);
            this.lblPret.TabIndex = 2;
            this.lblPret.Text = "Pret";
            // 
            // lblDurata
            // 
            this.lblDurata.AutoSize = true;
            this.lblDurata.Location = new System.Drawing.Point(447, 185);
            this.lblDurata.Name = "lblDurata";
            this.lblDurata.Size = new System.Drawing.Size(76, 13);
            this.lblDurata.TabIndex = 3;
            this.lblDurata.Text = "Durata(minute)";
            // 
            // lblActiv
            // 
            this.lblActiv.AutoSize = true;
            this.lblActiv.Location = new System.Drawing.Point(87, 186);
            this.lblActiv.Name = "lblActiv";
            this.lblActiv.Size = new System.Drawing.Size(31, 13);
            this.lblActiv.TabIndex = 4;
            this.lblActiv.Text = "Activ";
            // 
            // txtDescriere
            // 
            this.txtDescriere.Location = new System.Drawing.Point(449, 92);
            this.txtDescriere.Multiline = true;
            this.txtDescriere.Name = "txtDescriere";
            this.txtDescriere.Size = new System.Drawing.Size(288, 73);
            this.txtDescriere.TabIndex = 5;
            // 
            // txtDenumire
            // 
            this.txtDenumire.Location = new System.Drawing.Point(90, 92);
            this.txtDenumire.Name = "txtDenumire";
            this.txtDenumire.Size = new System.Drawing.Size(288, 20);
            this.txtDenumire.TabIndex = 6;
            // 
            // txtPret
            // 
            this.txtPret.Location = new System.Drawing.Point(90, 145);
            this.txtPret.Name = "txtPret";
            this.txtPret.Size = new System.Drawing.Size(288, 20);
            this.txtPret.TabIndex = 7;
            // 
            // nudDurata
            // 
            this.nudDurata.Increment = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.nudDurata.Location = new System.Drawing.Point(449, 201);
            this.nudDurata.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.nudDurata.Minimum = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.nudDurata.Name = "nudDurata";
            this.nudDurata.Size = new System.Drawing.Size(152, 20);
            this.nudDurata.TabIndex = 8;
            this.nudDurata.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            // 
            // chkActiv
            // 
            this.chkActiv.AutoSize = true;
            this.chkActiv.Checked = true;
            this.chkActiv.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActiv.Location = new System.Drawing.Point(90, 202);
            this.chkActiv.Name = "chkActiv";
            this.chkActiv.Size = new System.Drawing.Size(40, 17);
            this.chkActiv.TabIndex = 9;
            this.chkActiv.Text = "Da";
            this.chkActiv.UseVisualStyleBackColor = true;
            // 
            // dgvServicii
            // 
            this.dgvServicii.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvServicii.Location = new System.Drawing.Point(1, 272);
            this.dgvServicii.Name = "dgvServicii";
            this.dgvServicii.Size = new System.Drawing.Size(796, 175);
            this.dgvServicii.TabIndex = 10;
            this.dgvServicii.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvServicii_CellClick);
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(90, 240);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(82, 26);
            this.btnAdauga.TabIndex = 11;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnCurata
            // 
            this.btnCurata.Location = new System.Drawing.Point(354, 240);
            this.btnCurata.Name = "btnCurata";
            this.btnCurata.Size = new System.Drawing.Size(82, 26);
            this.btnCurata.TabIndex = 12;
            this.btnCurata.Text = "Curata";
            this.btnCurata.UseVisualStyleBackColor = true;
            this.btnCurata.Click += new System.EventHandler(this.btnCurata_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.Location = new System.Drawing.Point(266, 240);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(82, 26);
            this.btnSterge.TabIndex = 13;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // btnModifica
            // 
            this.btnModifica.Location = new System.Drawing.Point(178, 240);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(82, 26);
            this.btnModifica.TabIndex = 14;
            this.btnModifica.Text = "Modifica";
            this.btnModifica.UseVisualStyleBackColor = true;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            //
            // lblCauta
            //
            this.lblCauta.AutoSize = true;
            this.lblCauta.Location = new System.Drawing.Point(492, 247);
            this.lblCauta.Name = "lblCauta";
            this.lblCauta.Size = new System.Drawing.Size(38, 13);
            this.lblCauta.TabIndex = 15;
            this.lblCauta.Text = "Cauta:";
            //
            // txtCauta
            //
            this.txtCauta.Location = new System.Drawing.Point(536, 244);
            this.txtCauta.Name = "txtCauta";
            this.txtCauta.Size = new System.Drawing.Size(201, 20);
            this.txtCauta.TabIndex = 16;
            this.txtCauta.TextChanged += new System.EventHandler(this.txtCauta_TextChanged);
            //
            // FormServiciu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtCauta);
            this.Controls.Add(this.lblCauta);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnCurata);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.dgvServicii);
            this.Controls.Add(this.chkActiv);
            this.Controls.Add(this.nudDurata);
            this.Controls.Add(this.txtPret);
            this.Controls.Add(this.txtDenumire);
            this.Controls.Add(this.txtDescriere);
            this.Controls.Add(this.lblActiv);
            this.Controls.Add(this.lblDurata);
            this.Controls.Add(this.lblPret);
            this.Controls.Add(this.lblDescriere);
            this.Controls.Add(this.lblDenumire);
            this.Name = "FormServiciu";
            this.Text = "FormServiciu";
            this.Load += new System.EventHandler(this.FormServiciu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudDurata)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicii)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDenumire;
        private System.Windows.Forms.Label lblDescriere;
        private System.Windows.Forms.Label lblPret;
        private System.Windows.Forms.Label lblDurata;
        private System.Windows.Forms.Label lblActiv;
        private System.Windows.Forms.TextBox txtDescriere;
        private System.Windows.Forms.TextBox txtDenumire;
        private System.Windows.Forms.TextBox txtPret;
        private System.Windows.Forms.NumericUpDown nudDurata;
        private System.Windows.Forms.CheckBox chkActiv;
        private System.Windows.Forms.DataGridView dgvServicii;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnCurata;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Label lblCauta;
        private System.Windows.Forms.TextBox txtCauta;
    }
}