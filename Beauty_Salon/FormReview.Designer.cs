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
            this.cmbProgramare = new System.Windows.Forms.ComboBox();
            this.lblRating = new System.Windows.Forms.Label();
            this.nudRating = new System.Windows.Forms.NumericUpDown();
            this.lblDataReview = new System.Windows.Forms.Label();
            this.dtpDataReview = new System.Windows.Forms.DateTimePicker();
            this.lblComentariu = new System.Windows.Forms.Label();
            this.txtComentariu = new System.Windows.Forms.TextBox();
            this.pnlDate = new System.Windows.Forms.Panel();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnCurata = new System.Windows.Forms.Button();
            this.lblCauta = new System.Windows.Forms.Label();
            this.txtCauta = new System.Windows.Forms.TextBox();
            this.dgvReviewuri = new System.Windows.Forms.DataGridView();
            this.pnlImagine = new System.Windows.Forms.Panel();
            this.lblTitlu = new System.Windows.Forms.Label();
            this.lblSubtitlu = new System.Windows.Forms.Label();
            this.lblMod = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviewuri)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRating)).BeginInit();
            this.pnlDate.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblProgramare
            // 
            this.lblProgramare.AutoSize = true;
            this.lblProgramare.Location = new System.Drawing.Point(20, 14);
            this.lblProgramare.Name = "lblProgramare";
            this.lblProgramare.TabIndex = 1;
            this.lblProgramare.Text = "Programare (doar cele finalizate pot primi review)";
            // 
            // cmbProgramare
            // 
            this.cmbProgramare.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProgramare.FormattingEnabled = true;
            this.cmbProgramare.Location = new System.Drawing.Point(20, 36);
            this.cmbProgramare.Name = "cmbProgramare";
            this.cmbProgramare.Size = new System.Drawing.Size(545, 25);
            this.cmbProgramare.TabIndex = 2;
            // 
            // lblRating
            // 
            this.lblRating.AutoSize = true;
            this.lblRating.Location = new System.Drawing.Point(590, 14);
            this.lblRating.Name = "lblRating";
            this.lblRating.TabIndex = 3;
            this.lblRating.Text = "Rating (1 - 5 stele)";
            // 
            // nudRating
            // 
            this.nudRating.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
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
            this.nudRating.Location = new System.Drawing.Point(590, 36);
            this.nudRating.Name = "nudRating";
            this.nudRating.Size = new System.Drawing.Size(260, 25);
            this.nudRating.TabIndex = 4;
            this.nudRating.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblDataReview
            // 
            this.lblDataReview.AutoSize = true;
            this.lblDataReview.Location = new System.Drawing.Point(20, 80);
            this.lblDataReview.Name = "lblDataReview";
            this.lblDataReview.TabIndex = 5;
            this.lblDataReview.Text = "Data review-ului";
            // 
            // dtpDataReview
            // 
            this.dtpDataReview.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpDataReview.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDataReview.Location = new System.Drawing.Point(20, 102);
            this.dtpDataReview.Name = "dtpDataReview";
            this.dtpDataReview.Size = new System.Drawing.Size(260, 25);
            this.dtpDataReview.TabIndex = 6;
            // 
            // lblComentariu
            // 
            this.lblComentariu.AutoSize = true;
            this.lblComentariu.Location = new System.Drawing.Point(305, 80);
            this.lblComentariu.Name = "lblComentariu";
            this.lblComentariu.TabIndex = 7;
            this.lblComentariu.Text = "Comentariu";
            // 
            // txtComentariu
            // 
            this.txtComentariu.Multiline = true;
            this.txtComentariu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtComentariu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtComentariu.Location = new System.Drawing.Point(305, 102);
            this.txtComentariu.Name = "txtComentariu";
            this.txtComentariu.Size = new System.Drawing.Size(545, 52);
            this.txtComentariu.TabIndex = 8;
            // 
            // btnAdauga
            // 
            this.btnAdauga.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdauga.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdauga.Location = new System.Drawing.Point(280, 290);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(110, 38);
            this.btnAdauga.TabIndex = 9;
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
            this.btnModifica.TabIndex = 10;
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
            this.btnSterge.TabIndex = 11;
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
            this.btnCurata.TabIndex = 12;
            this.btnCurata.Text = "Curăță";
            this.btnCurata.UseVisualStyleBackColor = false;
            this.btnCurata.Click += new System.EventHandler(this.btnCurata_Click);
            // 
            // lblCauta
            // 
            this.lblCauta.AutoSize = true;
            this.lblCauta.Location = new System.Drawing.Point(838, 299);
            this.lblCauta.Name = "lblCauta";
            this.lblCauta.TabIndex = 13;
            this.lblCauta.Text = "Caută:";
            // 
            // txtCauta
            // 
            this.txtCauta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCauta.Location = new System.Drawing.Point(895, 296);
            this.txtCauta.Name = "txtCauta";
            this.txtCauta.Size = new System.Drawing.Size(255, 25);
            this.txtCauta.TabIndex = 14;
            this.txtCauta.TextChanged += new System.EventHandler(this.txtCauta_TextChanged);
            // 
            // dgvReviewuri
            // 
            this.dgvReviewuri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReviewuri.Location = new System.Drawing.Point(280, 346);
            this.dgvReviewuri.Name = "dgvReviewuri";
            this.dgvReviewuri.Size = new System.Drawing.Size(870, 352);
            this.dgvReviewuri.TabIndex = 15;
            this.dgvReviewuri.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReviewuri_CellClick);
            // 
            // pnlDate
            // 
            this.pnlDate.Controls.Add(this.lblProgramare);
            this.pnlDate.Controls.Add(this.cmbProgramare);
            this.pnlDate.Controls.Add(this.lblRating);
            this.pnlDate.Controls.Add(this.nudRating);
            this.pnlDate.Controls.Add(this.lblDataReview);
            this.pnlDate.Controls.Add(this.dtpDataReview);
            this.pnlDate.Controls.Add(this.lblComentariu);
            this.pnlDate.Controls.Add(this.txtComentariu);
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
            this.pnlImagine.TabIndex = 16;
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitlu.Location = new System.Drawing.Point(274, 14);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.TabIndex = 17;
            this.lblTitlu.Text = "Review-uri";
            // 
            // lblSubtitlu
            // 
            this.lblSubtitlu.AutoSize = true;
            this.lblSubtitlu.Location = new System.Drawing.Point(280, 64);
            this.lblSubtitlu.Name = "lblSubtitlu";
            this.lblSubtitlu.TabIndex = 18;
            this.lblSubtitlu.Text = "Părerile clienților despre serviciile noastre";
            // 
            // lblMod
            // 
            this.lblMod.Location = new System.Drawing.Point(900, 28);
            this.lblMod.Name = "lblMod";
            this.lblMod.Size = new System.Drawing.Size(250, 30);
            this.lblMod.TabIndex = 19;
            this.lblMod.Text = "Mod vizitator: doar vizualizare";
            this.lblMod.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMod.Visible = false;
            // 
            // FormReview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.dgvReviewuri);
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
            this.Name = "FormReview";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Review-uri";
            this.Load += new System.EventHandler(this.FormReview_Load);
            this.pnlDate.ResumeLayout(false);
            this.pnlDate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRating)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviewuri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblProgramare;
        private System.Windows.Forms.ComboBox cmbProgramare;
        private System.Windows.Forms.Label lblRating;
        private System.Windows.Forms.NumericUpDown nudRating;
        private System.Windows.Forms.Label lblDataReview;
        private System.Windows.Forms.DateTimePicker dtpDataReview;
        private System.Windows.Forms.Label lblComentariu;
        private System.Windows.Forms.TextBox txtComentariu;
        private System.Windows.Forms.Panel pnlDate;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnCurata;
        private System.Windows.Forms.Label lblCauta;
        private System.Windows.Forms.TextBox txtCauta;
        private System.Windows.Forms.DataGridView dgvReviewuri;
        private System.Windows.Forms.Panel pnlImagine;
        private System.Windows.Forms.Label lblTitlu;
        private System.Windows.Forms.Label lblSubtitlu;
        private System.Windows.Forms.Label lblMod;
    }
}
