namespace EwidencjaPojazdow
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblNrRej = new Label();
            lblMarka = new Label();
            lblModel = new Label();
            lblRok = new Label();
            lblDataPrzegladu = new Label();
            lblWlasciciel = new Label();
            txtNrRej = new TextBox();
            txtMarka = new TextBox();
            txtModel = new TextBox();
            txtRok = new TextBox();
            dtpPrzeglad = new DateTimePicker();
            txtWlasciciel = new TextBox();
            btnDodaj = new Button();
            dgvPojazdy = new DataGridView();
            btnRaport = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPojazdy).BeginInit();
            SuspendLayout();
            lblNrRej.AutoSize = true;
            lblNrRej.Location = new Point(12, 15);
            lblNrRej.Name = "lblNrRej";
            lblNrRej.Size = new Size(100, 15);
            lblNrRej.TabIndex = 0;
            lblNrRej.Text = "Nr rejestracyjny:";
            lblMarka.AutoSize = true;
            lblMarka.Location = new Point(12, 44);
            lblMarka.Name = "lblMarka";
            lblMarka.Size = new Size(43, 15);
            lblMarka.TabIndex = 1;
            lblMarka.Text = "Marka:";
            lblModel.AutoSize = true;
            lblModel.Location = new Point(12, 73);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(43, 15);
            lblModel.TabIndex = 2;
            lblModel.Text = "Model:";
            lblRok.AutoSize = true;
            lblRok.Location = new Point(12, 102);
            lblRok.Name = "lblRok";
            lblRok.Size = new Size(79, 15);
            lblRok.TabIndex = 3;
            lblRok.Text = "Rok produkcji:";
            lblDataPrzegladu.AutoSize = true;
            lblDataPrzegladu.Location = new Point(12, 131);
            lblDataPrzegladu.Name = "lblDataPrzegladu";
            lblDataPrzegladu.Size = new Size(85, 15);
            lblDataPrzegladu.TabIndex = 4;
            lblDataPrzegladu.Text = "Data przeglądu:";
            lblWlasciciel.AutoSize = true;
            lblWlasciciel.Location = new Point(12, 160);
            lblWlasciciel.Name = "lblWlasciciel";
            lblWlasciciel.Size = new Size(65, 15);
            lblWlasciciel.TabIndex = 5;
            lblWlasciciel.Text = "Właściciel:";
            txtNrRej.Location = new Point(120, 12);
            txtNrRej.Name = "txtNrRej";
            txtNrRej.Size = new Size(200, 23);
            txtNrRej.TabIndex = 6;
            txtMarka.Location = new Point(120, 41);
            txtMarka.Name = "txtMarka";
            txtMarka.Size = new Size(200, 23);
            txtMarka.TabIndex = 7;
            txtModel.Location = new Point(120, 70);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(200, 23);
            txtModel.TabIndex = 8;
            txtRok.Location = new Point(120, 99);
            txtRok.Name = "txtRok";
            txtRok.Size = new Size(200, 23);
            txtRok.TabIndex = 9;
            dtpPrzeglad.Format = DateTimePickerFormat.Short;
            dtpPrzeglad.Location = new Point(120, 128);
            dtpPrzeglad.Name = "dtpPrzeglad";
            dtpPrzeglad.Size = new Size(200, 23);
            dtpPrzeglad.TabIndex = 10;
            txtWlasciciel.Location = new Point(120, 157);
            txtWlasciciel.Name = "txtWlasciciel";
            txtWlasciciel.Size = new Size(200, 23);
            txtWlasciciel.TabIndex = 11;
            btnDodaj.Location = new Point(120, 195);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(120, 28);
            btnDodaj.TabIndex = 12;
            btnDodaj.Text = "Dodaj pojazd";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            dgvPojazdy.AllowUserToAddRows = false;
            dgvPojazdy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPojazdy.Location = new Point(12, 235);
            dgvPojazdy.Name = "dgvPojazdy";
            dgvPojazdy.ReadOnly = true;
            dgvPojazdy.Size = new Size(760, 303);
            dgvPojazdy.TabIndex = 13;
            btnRaport.Location = new Point(250, 195);
            btnRaport.Name = "btnRaport";
            btnRaport.Size = new Size(180, 28);
            btnRaport.TabIndex = 14;
            btnRaport.Text = "Raport – przegląd w tym miesiącu";
            btnRaport.UseVisualStyleBackColor = true;
            btnRaport.Click += btnRaport_Click;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 550);
            Controls.Add(btnRaport);
            Controls.Add(dgvPojazdy);
            Controls.Add(btnDodaj);
            Controls.Add(txtWlasciciel);
            Controls.Add(dtpPrzeglad);
            Controls.Add(txtRok);
            Controls.Add(txtModel);
            Controls.Add(txtMarka);
            Controls.Add(txtNrRej);
            Controls.Add(lblWlasciciel);
            Controls.Add(lblDataPrzegladu);
            Controls.Add(lblRok);
            Controls.Add(lblModel);
            Controls.Add(lblMarka);
            Controls.Add(lblNrRej);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ewidencja pojazdów";
            ((System.ComponentModel.ISupportInitialize)dgvPojazdy).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNrRej;
        private Label lblMarka;
        private Label lblModel;
        private Label lblRok;
        private Label lblDataPrzegladu;
        private Label lblWlasciciel;
        private TextBox txtNrRej;
        private TextBox txtMarka;
        private TextBox txtModel;
        private TextBox txtRok;
        private DateTimePicker dtpPrzeglad;
        private TextBox txtWlasciciel;
        private Button btnDodaj;
        private DataGridView dgvPojazdy;
        private Button btnRaport;
    }
}
