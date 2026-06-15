using Lab12.Dane;
using Lab12.Modele;
using Lab12.Uslugi;

namespace Lab12;

public partial class Form1 : Form
{
    private List<Sesja> listaSesji = new();
    private Sesja? wybranaSesja;

    public Form1()
    {
        InitializeComponent();
        ZaladujSesje();
    }

    private void ZaladujSesje()
    {
        listaSesji = BazaDanych.PobierzSesje();
        listBoxSesje.DataSource = null;
        listBoxSesje.DataSource = listaSesji;
        listBoxSesje.DisplayMember = nameof(Sesja.Tytul);

        if (listaSesji.Count > 0)
        {
            listBoxSesje.SelectedIndex = 0;
        }
        else
        {
            dataGridViewWpisy.DataSource = null;
            labelWybranaSesja.Text = "Brak wybranej sesji";
        }
    }

    private void ZaladujWpisy()
    {
        if (wybranaSesja == null)
        {
            dataGridViewWpisy.DataSource = null;
            return;
        }

        var wpisy = BazaDanych.PobierzWpisy(wybranaSesja.Id)
            .Select(wpis => new
            {
                wpis.Id,
                Data = wpis.DataUtworzenia.ToString("yyyy-MM-dd HH:mm"),
                Treść = wpis.Tresc,
                Załączniki = string.Join(", ", BazaDanych.PobierzZalaczniki(wpis.Id).Select(z => z.NazwaPliku))
            })
            .ToList();

        dataGridViewWpisy.DataSource = wpisy;
        dataGridViewWpisy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    private void listBoxSesje_SelectedIndexChanged(object sender, EventArgs e)
    {
        wybranaSesja = listBoxSesje.SelectedItem as Sesja;

        if (wybranaSesja != null)
        {
            labelWybranaSesja.Text = $"Wybrana sesja: {wybranaSesja.Tytul}";
            ZaladujWpisy();
        }
    }

    private void buttonNowaSesja_Click(object sender, EventArgs e)
    {
        using var formularz = new Form2();
        if (formularz.ShowDialog() == DialogResult.OK)
        {
            ZaladujSesje();
        }
    }

    private void buttonDodajWpis_Click(object sender, EventArgs e)
    {
        if (wybranaSesja == null)
        {
            MessageBox.Show("Najpierw wybierz sesję.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var formularz = new Form3(wybranaSesja.Id);
        if (formularz.ShowDialog() == DialogResult.OK)
        {
            ZaladujWpisy();
        }
    }

    private void buttonEksportPdf_Click(object sender, EventArgs e)
    {
        if (wybranaSesja == null)
        {
            MessageBox.Show("Najpierw wybierz sesję do eksportu.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var oknoZapisu = new SaveFileDialog
        {
            Filter = "Plik PDF (*.pdf)|*.pdf",
            FileName = $"Raport_{wybranaSesja.Tytul}.pdf"
        };

        if (oknoZapisu.ShowDialog() == DialogResult.OK)
        {
            UslugaPdf.EksportujSesjeDoPdf(wybranaSesja, oknoZapisu.FileName);
            MessageBox.Show("Raport PDF został zapisany.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void buttonOdswiez_Click(object sender, EventArgs e)
    {
        ZaladujSesje();
    }
}
