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
            this.txtDenumire = new System.Windows.Forms.TextBox();
            this.lblPret = new System.Windows.Forms.Label();
            this.txtPret = new System.Windows.Forms.TextBox();
            this.lblDurata = new System.Windows.Forms.Label();
            this.nudDurata = new System.Windows.Forms.NumericUpDown();
            this.lblDescriere = new System.Windows.Forms.Label();
            this.txtDescriere = new System.Windows.Forms.TextBox();
            this.lblActiv = new System.Windows.Forms.Label();
            this.chkActiv = new System.Windows.Forms.CheckBox();
            this.pnlDate = new System.Windows.Forms.Panel();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnCurata = new System.Windows.Forms.Button();
            this.lblCauta = new System.Windows.Forms.Label();
            this.txtCauta = new System.Windows.Forms.TextBox();
            this.dgvServicii = new System.Windows.Forms.DataGridView();
            this.pnlImagine = new System.Windows.Forms.Panel();
            this.lblTitlu = new System.Windows.Forms.Label();
            this.lblSubtitlu = new System.Windows.Forms.Label();
            this.lblMod = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicii)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDurata)).BeginInit();
            this.pnlDate.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDenumire
            // 
            this.lblDenumire.AutoSize = true;
            this.lblDenumire.Location = new System.Drawing.Point(20, 14);
            this.lblDenumire.Name = "lblDenumire";
            this.lblDenumire.TabIndex = 1;
            this.lblDenumire.Text = "Denumire";
            // 
            // txtDenumire
            // 
            this.txtDenumire.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDenumire.Location = new System.Drawing.Point(20, 36);
            this.txtDenumire.Name = "txtDenumire";
            this.txtDenumire.Size = new System.Drawing.Size(260, 25);
            this.txtDenumire.TabIndex = 2;
            // 
            // lblPret
            // 
            this.lblPret.AutoSize = true;
            this.lblPret.Location = new System.Drawing.Point(305, 14);
            this.lblPret.Name = "lblPret";
            this.lblPret.TabIndex = 3;
            this.lblPret.Text = "Preț (lei)";
            // 
            // txtPret
            // 
            this.txtPret.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPret.Location = new System.Drawing.Point(305, 36);
            this.txtPret.Name = "txtPret";
            this.txtPret.Size = new System.Drawing.Size(260, 25);
            this.txtPret.TabIndex = 4;
            // 
            // lblDurata
            // 
            this.lblDurata.AutoSize = true;
            this.lblDurata.Location = new System.Drawing.Point(590, 14);
            this.lblDurata.Name = "lblDurata";
            this.lblDurata.TabIndex = 5;
            this.lblDurata.Text = "Durată (minute)";
            // 
            // nudDurata
            // 
            this.nudDurata.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudDurata.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.nudDurata.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudDurata.Location = new System.Drawing.Point(590, 36);
            this.nudDurata.Name = "nudDurata";
            this.nudDurata.Size = new System.Drawing.Size(260, 25);
            this.nudDurata.TabIndex = 6;
            this.nudDurata.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            // 
            // lblDescriere
            // 
            this.lblDescriere.AutoSize = true;
            this.lblDescriere.Location = new System.Drawing.Point(20, 80);
            this.lblDescriere.Name = "lblDescriere";
            this.lblDescriere.TabIndex = 7;
            this.lblDescriere.Text = "Descriere";
            // 
            // txtDescriere
            // 
            this.txtDescriere.Multiline = true;
            this.txtDescriere.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescriere.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescriere.Location = new System.Drawing.Point(20, 102);
            this.txtDescriere.Name = "txtDescriere";
            this.txtDescriere.Size = new System.Drawing.Size(545, 52);
            this.txtDescriere.TabIndex = 8;
            // 
            // lblActiv
            // 
            this.lblActiv.AutoSize = true;
            this.lblActiv.Location = new System.Drawing.Point(590, 80);
            this.lblActiv.Name = "lblActiv";
            this.lblActiv.TabIndex = 9;
            this.lblActiv.Text = "Stare";
            // 
            // chkActiv
            // 
            this.chkActiv.AutoSize = true;
            this.chkActiv.Checked = true;
            this.chkActiv.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActiv.Text = "Serviciu activ";
            this.chkActiv.UseVisualStyleBackColor = true;
            this.chkActiv.Location = new System.Drawing.Point(590, 105);
            this.chkActiv.Name = "chkActiv";
            this.chkActiv.TabIndex = 10;
            // 
            // btnAdauga
            // 
            this.btnAdauga.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdauga.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdauga.Location = new System.Drawing.Point(280, 290);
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
            this.btnModifica.Location = new System.Drawing.Point(400, 290);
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
            this.btnSterge.Location = new System.Drawing.Point(520, 290);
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
            this.btnCurata.Location = new System.Drawing.Point(640, 290);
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
            this.lblCauta.Location = new System.Drawing.Point(838, 299);
            this.lblCauta.Name = "lblCauta";
            this.lblCauta.TabIndex = 15;
            this.lblCauta.Text = "Caută:";
            // 
            // txtCauta
            // 
            this.txtCauta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCauta.Location = new System.Drawing.Point(895, 296);
            this.txtCauta.Name = "txtCauta";
            this.txtCauta.Size = new System.Drawing.Size(255, 25);
            this.txtCauta.TabIndex = 16;
            this.txtCauta.TextChanged += new System.EventHandler(this.txtCauta_TextChanged);
            // 
            // dgvServicii
            // 
            this.dgvServicii.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvServicii.Location = new System.Drawing.Point(280, 346);
            this.dgvServicii.Name = "dgvServicii";
            this.dgvServicii.Size = new System.Drawing.Size(870, 352);
            this.dgvServicii.TabIndex = 17;
            this.dgvServicii.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvServicii_CellClick);
            // 
            // pnlDate
            // 
            this.pnlDate.Controls.Add(this.lblDenumire);
            this.pnlDate.Controls.Add(this.txtDenumire);
            this.pnlDate.Controls.Add(this.lblPret);
            this.pnlDate.Controls.Add(this.txtPret);
            this.pnlDate.Controls.Add(this.lblDurata);
            this.pnlDate.Controls.Add(this.nudDurata);
            this.pnlDate.Controls.Add(this.lblDescriere);
            this.pnlDate.Controls.Add(this.txtDescriere);
            this.pnlDate.Controls.Add(this.lblActiv);
            this.pnlDate.Controls.Add(this.chkActiv);
            this.pnlDate.Location = new System.Drawing.Point(280, 100);
            this.pnlDate.Name = "pnlDate";
            this.pnlDate.Size = new System.Drawing.Size(870, 174);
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
            this.lblTitlu.Text = "Servicii";
            // 
            // lblSubtitlu
            // 
            this.lblSubtitlu.AutoSize = true;
            this.lblSubtitlu.Location = new System.Drawing.Point(280, 64);
            this.lblSubtitlu.Name = "lblSubtitlu";
            this.lblSubtitlu.TabIndex = 20;
            this.lblSubtitlu.Text = "Serviciile oferite de salon, prețuri și durată";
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
            // FormServiciu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.dgvServicii);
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
            this.Name = "FormServiciu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Servicii";
            this.Load += new System.EventHandler(this.FormServiciu_Load);
            this.pnlDate.ResumeLayout(false);
            this.pnlDate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDurata)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicii)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDenumire;
        private System.Windows.Forms.TextBox txtDenumire;
        private System.Windows.Forms.Label lblPret;
        private System.Windows.Forms.TextBox txtPret;
        private System.Windows.Forms.Label lblDurata;
        private System.Windows.Forms.NumericUpDown nudDurata;
        private System.Windows.Forms.Label lblDescriere;
        private System.Windows.Forms.TextBox txtDescriere;
        private System.Windows.Forms.Label lblActiv;
        private System.Windows.Forms.CheckBox chkActiv;
        private System.Windows.Forms.Panel pnlDate;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnCurata;
        private System.Windows.Forms.Label lblCauta;
        private System.Windows.Forms.TextBox txtCauta;
        private System.Windows.Forms.DataGridView dgvServicii;
        private System.Windows.Forms.Panel pnlImagine;
        private System.Windows.Forms.Label lblTitlu;
        private System.Windows.Forms.Label lblSubtitlu;
        private System.Windows.Forms.Label lblMod;
    }
}
