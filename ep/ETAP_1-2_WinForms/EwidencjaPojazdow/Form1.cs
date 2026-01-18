using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;


namespace EwidencjaPojazdow
{
    public partial class Form1 : Form
    {
        private BindingList<Pojazd> pojazdy = new BindingList<Pojazd>();

        public Form1()
        {
            InitializeComponent();

            dataGridViewPojazdy.AutoGenerateColumns = true;
            dataGridViewPojazdy.DataSource = pojazdy;
        }

        private void buttonDodaj_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxRok.Text, out int rok))
            {
                MessageBox.Show("Rok produkcji musi być liczbą.");
                return;
            }

            Pojazd p = new Pojazd
            {
                NumerRejestracyjny = textBoxRejestracja.Text,
                Marka = textBoxMarka.Text,
                Model = textBoxModel.Text,
                RokProdukcji = rok,
                Wlasciciel = textBoxWlasciciel.Text,
                DataPrzegladu = dateTimePickerPrzeglad.Value.Date
            };

            pojazdy.Add(p);
            OdświeżRaport();

        }

        private PojazdyDataSet PrzygotujDaneRaportuWTymMiesiacu()
        {
            var ds = new PojazdyDataSet();
            var tabela = ds.PojazdyDoPrzegladu;

            DateTime teraz = DateTime.Now;

            var lista = pojazdy
                .Where(p => p.DataPrzegladu.Month == teraz.Month
                         && p.DataPrzegladu.Year == teraz.Year)
                .ToList();

            foreach (var p in lista)
            {
                tabela.Rows.Add(
                    p.NumerRejestracyjny,
                    p.Marka,
                    p.Wlasciciel,
                    p.DataPrzegladu.Date
                );
            }

            return ds;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            reportViewer1.ProcessingMode = ProcessingMode.Local;
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "EwidencjaPojazdow.RaportPrzegladyWTymMiesiacu.rdlc";

            var ds = PrzygotujDaneRaportuWTymMiesiacu();

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(
            new ReportDataSource("PojazdyDoPrzegladu", ds.PojazdyDoPrzegladu.AsEnumerable())
            );

            reportViewer1.RefreshReport();
        }

        private void buttonPdf_Click(object sender, EventArgs e)
        {
            byte[] bytes = reportViewer1.LocalReport.Render(
                "PDF", null, out _, out _, out _, out _, out _);

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF (*.pdf)|*.pdf";
                sfd.FileName = "Raport_przeglady.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllBytes(sfd.FileName, bytes);
                }
            }
        }

        private void OdświeżRaport()
        {
            var ds = PrzygotujDaneRaportuWTymMiesiacu();

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource(
                    "PojazdyDoPrzegladu",
                    ds.PojazdyDoPrzegladu.AsEnumerable()
                )
            );

            reportViewer1.RefreshReport();
        }
    }
}
