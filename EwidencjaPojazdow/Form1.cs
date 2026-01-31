namespace EwidencjaPojazdow
{
    public partial class Form1 : Form
    {
        private readonly List<Pojazd> _pojazdy = new();

        public Form1()
        {
            InitializeComponent();
            KonfigurujTabele();
        }

        private void KonfigurujTabele()
        {
            dgvPojazdy.Columns.Clear();
            dgvPojazdy.Columns.Add("NrRej", "Nr rejestracyjny");
            dgvPojazdy.Columns.Add("Marka", "Marka");
            dgvPojazdy.Columns.Add("Model", "Model");
            dgvPojazdy.Columns.Add("Rok", "Rok produkcji");
            dgvPojazdy.Columns.Add("DataPrzegladu", "Data przeglądu");
            dgvPojazdy.Columns.Add("Wlasciciel", "Właściciel");
        }

        private void btnDodaj_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNrRej.Text))
            {
                MessageBox.Show("Podaj numer rejestracyjny.", "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtRok.Text, out var rok) || rok < 1900 || rok > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Podaj poprawny rok produkcji.", "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var p = new Pojazd
            {
                NrRejestracyjny = txtNrRej.Text.Trim(),
                Marka = txtMarka.Text.Trim(),
                Model = txtModel.Text.Trim(),
                RokProdukcji = rok,
                DataPrzegladu = dtpPrzeglad.Value.Date,
                Wlasciciel = txtWlasciciel.Text.Trim()
            };
            _pojazdy.Add(p);
            OdswiezTabele();
            txtNrRej.Clear();
            txtMarka.Clear();
            txtModel.Clear();
            txtRok.Clear();
            txtWlasciciel.Clear();
            dtpPrzeglad.Value = DateTime.Now.AddYears(1);
        }

        private void OdswiezTabele()
        {
            dgvPojazdy.Rows.Clear();
            foreach (var p in _pojazdy)
            {
                dgvPojazdy.Rows.Add(p.NrRejestracyjny, p.Marka, p.Model, p.RokProdukcji,
                    p.DataPrzegladu.ToShortDateString(), p.Wlasciciel);
            }
        }

        private void btnRaport_Click(object? sender, EventArgs e)
        {
            var raport = new FormRaport(_pojazdy);
            raport.ShowDialog();
        }
    }

    public class Pojazd
    {
        public string NrRejestracyjny { get; set; } = "";
        public string Marka { get; set; } = "";
        public string Model { get; set; } = "";
        public int RokProdukcji { get; set; }
        public DateTime DataPrzegladu { get; set; }
        public string Wlasciciel { get; set; } = "";
    }
}
