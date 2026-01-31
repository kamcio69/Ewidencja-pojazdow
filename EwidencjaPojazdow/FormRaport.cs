using Microsoft.Reporting.WinForms;

namespace EwidencjaPojazdow
{
    public partial class FormRaport : Form
    {
        private readonly List<Pojazd> _pojazdy;

        public FormRaport(List<Pojazd> pojazdy)
        {
            _pojazdy = pojazdy ?? new List<Pojazd>();
            InitializeComponent();
        }

        private void FormRaport_Load(object? sender, EventArgs e)
        {
            var teraz = DateTime.Now;
            var poczatekMiesiaca = new DateTime(teraz.Year, teraz.Month, 1);
            var koniecMiesiaca = poczatekMiesiaca.AddMonths(1).AddDays(-1);
            var wTymMiesiacu = _pojazdy
                .Where(p => p.DataPrzegladu.Date >= poczatekMiesiaca && p.DataPrzegladu.Date <= koniecMiesiaca)
                .OrderBy(p => p.DataPrzegladu)
                .Select(p => new
                {
                    p.NrRejestracyjny,
                    p.Marka,
                    p.Wlasciciel,
                    DataPrzegladu = p.DataPrzegladu.ToShortDateString()
                })
                .ToList();
            var dt = new System.Data.DataTable("PojazdyPrzeglad");
            dt.Columns.Add("NrRejestracyjny", typeof(string));
            dt.Columns.Add("Marka", typeof(string));
            dt.Columns.Add("Wlasciciel", typeof(string));
            dt.Columns.Add("DataPrzegladu", typeof(string));
            foreach (var r in wTymMiesiacu)
            {
                dt.Rows.Add(r.NrRejestracyjny, r.Marka, r.Wlasciciel, r.DataPrzegladu);
            }
            var rds = new ReportDataSource("DataSetPrzeglad", dt);
            reportViewer1.LocalReport.ReportPath = Path.Combine(AppContext.BaseDirectory, "Report1.rdlc");
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);
            reportViewer1.RefreshReport();
        }
    }
}
