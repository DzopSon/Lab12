using Lab12.Dane;
using Lab12.Modele;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Lab12.Uslugi;

public static class UslugaPdf
{
    public static void EksportujSesjeDoPdf(Sesja sesja, string sciezkaZapisu)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var wpisy = BazaDanych.PobierzWpisy(sesja.Id);

        Document.Create(dokument =>
        {
            dokument.Page(strona =>
            {
                strona.Margin(40);
                strona.Size(PageSizes.A4);
                strona.DefaultTextStyle(x => x.FontSize(11));

                strona.Header()
                    .Text("Raport sesji bioinformatycznej")
                    .SemiBold()
                    .FontSize(20)
                    .FontColor(Colors.Blue.Medium);

                strona.Content().Column(kolumna =>
                {
                    kolumna.Spacing(12);

                    kolumna.Item().Text($"Tytuł sesji: {sesja.Tytul}").Bold();
                    kolumna.Item().Text($"Data utworzenia: {sesja.DataUtworzenia:yyyy-MM-dd HH:mm}");
                    kolumna.Item().LineHorizontal(1);

                    if (wpisy.Count == 0)
                    {
                        kolumna.Item().Text("Brak wpisów w tej sesji.");
                    }
                    else
                    {
                        foreach (var wpis in wpisy)
                        {
                            kolumna.Item().Border(1).Padding(10).Column(blok =>
                            {
                                blok.Spacing(5);
                                blok.Item().Text($"Wpis z dnia: {wpis.DataUtworzenia:yyyy-MM-dd HH:mm}").Bold();
                                blok.Item().Text(wpis.Tresc);

                                var zalaczniki = BazaDanych.PobierzZalaczniki(wpis.Id);
                                if (zalaczniki.Count > 0)
                                {
                                    blok.Item().Text("Załączniki:").Bold();
                                    foreach (var zalacznik in zalaczniki)
                                    {
                                        blok.Item().Text($"- {zalacznik.NazwaPliku} ({zalacznik.SciezkaPliku})");
                                    }
                                }
                            });
                        }
                    }
                });

                strona.Footer()
                    .AlignCenter()
                    .Text(tekst =>
                    {
                        tekst.Span("Strona ");
                        tekst.CurrentPageNumber();
                        tekst.Span(" / ");
                        tekst.TotalPages();
                    });
            });
        }).GeneratePdf(sciezkaZapisu);
    }
}
