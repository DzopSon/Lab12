using Lab12.Dane;

namespace Lab12;

public partial class Form2 : Form
{
    public Form2()
    {
        InitializeComponent();
    }

    private void buttonZapisz_Click(object sender, EventArgs e)
    {
        string tytul = textBoxTytul.Text.Trim();

        if (string.IsNullOrWhiteSpace(tytul))
        {
            MessageBox.Show("Podaj tytuł sesji.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        BazaDanych.DodajSesje(tytul);
        DialogResult = DialogResult.OK;
        Close();
    }

    private void buttonAnuluj_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
