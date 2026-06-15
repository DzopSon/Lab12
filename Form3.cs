using Lab12.Dane;

namespace Lab12;

public partial class Form3 : Form
{
    private readonly int sesjaId;
    private readonly List<string> wybraneSciezkiPlikow = new();

    public Form3(int sesjaId)
    {
        InitializeComponent();
        this.sesjaId = sesjaId;
    }

    private void buttonDodajZalacznik_Click(object sender, EventArgs e)
    {
        using var oknoWyboruPliku = new OpenFileDialog
        {
            Title = "Wybierz załączniki",
            Filter = "Obsługiwane pliki|*.fasta;*.fa;*.csv;*.png;*.jpg;*.jpeg;*.txt|Wszystkie pliki|*.*",
            Multiselect = true
        };

        if (oknoWyboruPliku.ShowDialog() == DialogResult.OK)
        {
            wybraneSciezkiPlikow.Clear();
            wybraneSciezkiPlikow.AddRange(oknoWyboruPliku.FileNames);
            labelZalaczniki.Text = "Wybrane pliki: " + string.Join(", ", wybraneSciezkiPlikow.Select(Path.GetFileName));
        }
    }

    private void buttonZapisz_Click(object sender, EventArgs e)
    {
        string tresc = textBoxTresc.Text.Trim();

        if (string.IsNullOrWhiteSpace(tresc))
        {
            MessageBox.Show("Wpis nie może być pusty.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int wpisId = BazaDanych.DodajWpis(sesjaId, tresc);
        ZapiszZalaczniki(wpisId);

        DialogResult = DialogResult.OK;
        Close();
    }

    private void ZapiszZalaczniki(int wpisId)
    {
        if (wybraneSciezkiPlikow.Count == 0)
        {
            return;
        }

        string folderZalacznikow = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Zalaczniki");
        Directory.CreateDirectory(folderZalacznikow);

        foreach (string oryginalnaSciezka in wybraneSciezkiPlikow)
        {
            string nazwaPliku = Path.GetFileName(oryginalnaSciezka);
            string nowaNazwaPliku = $"{Guid.NewGuid()}_{nazwaPliku}";
            string nowaSciezka = Path.Combine(folderZalacznikow, nowaNazwaPliku);

            File.Copy(oryginalnaSciezka, nowaSciezka, overwrite: true);
            BazaDanych.DodajZalacznik(wpisId, nazwaPliku, nowaSciezka);
        }
    }

    private void buttonAnuluj_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
