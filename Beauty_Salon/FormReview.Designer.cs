namespace Beauty_Salon
{
    partial class FormReview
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
            this.lblRating = new System.Windows.Forms.Label();
            this.lblDataReview = new System.Windows.Forms.Label();
            this.lblComentariu = new System.Windows.Forms.Label();
            this.cmbProgramare = new System.Windows.Forms.ComboBox();
            this.nudRating = new System.Windows.Forms.NumericUpDown();
            this.dtpDataReview = new System.Windows.Forms.DateTimePicker();
            this.txtComentariu = new System.Windows.Forms.TextBox();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnCurata = new System.Windows.Forms.Button();
            this.lblCauta = new System.Windows.Forms.Label();
            this.txtCauta = new System.Windows.Forms.TextBox();
            this.dgvReviewuri = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudRating)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviewuri)).BeginInit();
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
            // lblRating
            //
            this.lblRating.AutoSize = true;
            this.lblRating.Location = new System.Drawing.Point(550, 15);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(70, 13);
            this.lblRating.TabIndex = 1;
            this.lblRating.Text = "Rating (1 - 5)";
            //
            // lblDataReview
            //
            this.lblDataReview.AutoSize = true;
            this.lblDataReview.Location = new System.Drawing.Point(30, 65);
            this.lblDataReview.Name = "lblDataReview";
            this.lblDataReview.Size = new System.Drawing.Size(66, 13);
            this.lblDataReview.TabIndex = 2;
            this.lblDataReview.Text = "Data review";
            //
            // lblComentariu
            //
            this.lblComentariu.AutoSize = true;
            this.lblComentariu.Location = new System.Drawing.Point(290, 65);
            this.lblComentariu.Name = "lblComentariu";
            this.lblComentariu.Size = new System.Drawing.Size(60, 13);
            this.lblComentariu.TabIndex = 3;
            this.lblComentariu.Text = "Comentariu";
            //
            // cmbProgramare
            //
            this.cmbProgramare.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProgramare.FormattingEnabled = true;
            this.cmbProgramare.Location = new System.Drawing.Point(33, 31);
            this.cmbProgramare.Name = "cmbProgramare";
            this.cmbProgramare.Size = new System.Drawing.Size(490, 21);
            this.cmbProgramare.TabIndex = 4;
            //
            // nudRating
            //
            this.nudRating.Location = new System.Drawing.Point(553, 31);
            this.nudRating.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudRating.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudRating.Name = "nudRating";
            this.nudRating.Size = new System.Drawing.Size(120, 20);
            this.nudRating.TabIndex = 5;
            this.nudRating.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            //
            // dtpDataReview
            //
            this.dtpDataReview.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpDataReview.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDataReview.Location = new System.Drawing.Point(33, 81);
            this.dtpDataReview.Name = "dtpDataReview";
            this.dtpDataReview.Size = new System.Drawing.Size(230, 20);
            this.dtpDataReview.TabIndex = 6;
            //
            // txtComentariu
            //
            this.txtComentariu.Location = new System.Drawing.Point(293, 81);
            this.txtComentariu.Multiline = true;
            this.txtComentariu.Name = "txtComentariu";
            this.txtComentariu.Size = new System.Drawing.Size(490, 50);
            this.txtComentariu.TabIndex = 7;
            //
            // btnAdauga
            //
            this.btnAdauga.Location = new System.Drawing.Point(33, 145);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(82, 26);
            this.btnAdauga.TabIndex = 8;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            //
            // btnModifica
            //
            this.btnModifica.Location = new System.Drawing.Point(121, 145);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(82, 26);
            this.btnModifica.TabIndex = 9;
            this.btnModifica.Text = "Modifica";
            this.btnModifica.UseVisualStyleBackColor = true;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            //
            // btnSterge
            //
            this.btnSterge.Location = new System.Drawing.Point(209, 145);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(82, 26);
            this.btnSterge.TabIndex = 10;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            //
            // btnCurata
            //
            this.btnCurata.Location = new System.Drawing.Point(297, 145);
            this.btnCurata.Name = "btnCurata";
            this.btnCurata.Size = new System.Drawing.Size(82, 26);
            this.btnCurata.TabIndex = 11;
            this.btnCurata.Text = "Curata";
            this.btnCurata.UseVisualStyleBackColor = true;
            this.btnCurata.Click += new System.EventHandler(this.btnCurata_Click);
            //
            // lblCauta
            //
            this.lblCauta.AutoSize = true;
            this.lblCauta.Location = new System.Drawing.Point(538, 152);
            this.lblCauta.Name = "lblCauta";
            this.lblCauta.Size = new System.Drawing.Size(38, 13);
            this.lblCauta.TabIndex = 12;
            this.lblCauta.Text = "Cauta:";
            //
            // txtCauta
            //
            this.txtCauta.Location = new System.Drawing.Point(582, 149);
            this.txtCauta.Name = "txtCauta";
            this.txtCauta.Size = new System.Drawing.Size(201, 20);
            this.txtCauta.TabIndex = 13;
            this.txtCauta.TextChanged += new System.EventHandler(this.txtCauta_TextChanged);
            //
            // dgvReviewuri
            //
            this.dgvReviewuri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReviewuri.Location = new System.Drawing.Point(1, 185);
            this.dgvReviewuri.Name = "dgvReviewuri";
            this.dgvReviewuri.Size = new System.Drawing.Size(798, 263);
            this.dgvReviewuri.TabIndex = 14;
            this.dgvReviewuri.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReviewuri_CellClick);
            //
            // FormReview
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvReviewuri);
            this.Controls.Add(this.txtCauta);
            this.Controls.Add(this.lblCauta);
            this.Controls.Add(this.btnCurata);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.txtComentariu);
            this.Controls.Add(this.dtpDataReview);
            this.Controls.Add(this.nudRating);
            this.Controls.Add(this.cmbProgramare);
            this.Controls.Add(this.lblComentariu);
            this.Controls.Add(this.lblDataReview);
            this.Controls.Add(this.lblRating);
            this.Controls.Add(this.lblProgramare);
            this.Name = "FormReview";
            this.Text = "Gestionare Review-uri";
            this.Load += new System.EventHandler(this.FormReview_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudRating)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviewuri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblProgramare;
        private System.Windows.Forms.Label lblRating;
        private System.Windows.Forms.Label lblDataReview;
        private System.Windows.Forms.Label lblComentariu;
        private System.Windows.Forms.ComboBox cmbProgramare;
        private System.Windows.Forms.NumericUpDown nudRating;
        private System.Windows.Forms.DateTimePicker dtpDataReview;
        private System.Windows.Forms.TextBox txtComentariu;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnCurata;
        private System.Windows.Forms.Label lblCauta;
        private System.Windows.Forms.TextBox txtCauta;
        private System.Windows.Forms.DataGridView dgvReviewuri;
    }
}
