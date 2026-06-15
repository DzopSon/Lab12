using Lab12.Modele;
using Microsoft.Data.Sqlite;

namespace Lab12.Dane;

public static class BazaDanych
{
    private static readonly string SciezkaBazy = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lab12.db");
    private static readonly string TekstPolaczenia = $"Data Source={SciezkaBazy}";

    public static void Inicjalizuj()
    {
        using var polaczenie = new SqliteConnection(TekstPolaczenia);
        polaczenie.Open();

        string zapytanie = @"
            CREATE TABLE IF NOT EXISTS Sesje (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Tytul TEXT NOT NULL,
                DataUtworzenia TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Wpisy (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                SesjaId INTEGER NOT NULL,
                Tresc TEXT NOT NULL,
                DataUtworzenia TEXT NOT NULL,
                FOREIGN KEY(SesjaId) REFERENCES Sesje(Id)
            );

            CREATE TABLE IF NOT EXISTS Zalaczniki (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                WpisId INTEGER NOT NULL,
                NazwaPliku TEXT NOT NULL,
                SciezkaPliku TEXT NOT NULL,
                FOREIGN KEY(WpisId) REFERENCES Wpisy(Id)
            );";

        using var komenda = new SqliteCommand(zapytanie, polaczenie);
        komenda.ExecuteNonQuery();
    }

    public static List<Sesja> PobierzSesje()
    {
        var sesje = new List<Sesja>();

        using var polaczenie = new SqliteConnection(TekstPolaczenia);
        polaczenie.Open();

        using var komenda = new SqliteCommand("SELECT Id, Tytul, DataUtworzenia FROM Sesje ORDER BY DataUtworzenia DESC", polaczenie);
        using var czytnik = komenda.ExecuteReader();

        while (czytnik.Read())
        {
            sesje.Add(new Sesja
            {
                Id = czytnik.GetInt32(0),
                Tytul = czytnik.GetString(1),
                DataUtworzenia = DateTime.Parse(czytnik.GetString(2))
            });
        }

        return sesje;
    }

    public static int DodajSesje(string tytul)
    {
        using var polaczenie = new SqliteConnection(TekstPolaczenia);
        polaczenie.Open();

        using var komenda = new SqliteCommand(@"
            INSERT INTO Sesje (Tytul, DataUtworzenia)
            VALUES ($tytul, $dataUtworzenia);
            SELECT last_insert_rowid();", polaczenie);

        komenda.Parameters.AddWithValue("$tytul", tytul);
        komenda.Parameters.AddWithValue("$dataUtworzenia", DateTime.Now.ToString("O"));

        return Convert.ToInt32(komenda.ExecuteScalar());
    }

    public static List<Wpis> PobierzWpisy(int sesjaId)
    {
        var wpisy = new List<Wpis>();

        using var polaczenie = new SqliteConnection(TekstPolaczenia);
        polaczenie.Open();

        using var komenda = new SqliteCommand(@"
            SELECT Id, SesjaId, Tresc, DataUtworzenia
            FROM Wpisy
            WHERE SesjaId = $sesjaId
            ORDER BY DataUtworzenia DESC", polaczenie);

        komenda.Parameters.AddWithValue("$sesjaId", sesjaId);
        using var czytnik = komenda.ExecuteReader();

        while (czytnik.Read())
        {
            wpisy.Add(new Wpis
            {
                Id = czytnik.GetInt32(0),
                SesjaId = czytnik.GetInt32(1),
                Tresc = czytnik.GetString(2),
                DataUtworzenia = DateTime.Parse(czytnik.GetString(3))
            });
        }

        return wpisy;
    }

    public static int DodajWpis(int sesjaId, string tresc)
    {
        using var polaczenie = new SqliteConnection(TekstPolaczenia);
        polaczenie.Open();

        using var komenda = new SqliteCommand(@"
            INSERT INTO Wpisy (SesjaId, Tresc, DataUtworzenia)
            VALUES ($sesjaId, $tresc, $dataUtworzenia);
            SELECT last_insert_rowid();", polaczenie);

        komenda.Parameters.AddWithValue("$sesjaId", sesjaId);
        komenda.Parameters.AddWithValue("$tresc", tresc);
        komenda.Parameters.AddWithValue("$dataUtworzenia", DateTime.Now.ToString("O"));

        return Convert.ToInt32(komenda.ExecuteScalar());
    }

    public static void DodajZalacznik(int wpisId, string nazwaPliku, string sciezkaPliku)
    {
        using var polaczenie = new SqliteConnection(TekstPolaczenia);
        polaczenie.Open();

        using var komenda = new SqliteCommand(@"
            INSERT INTO Zalaczniki (WpisId, NazwaPliku, SciezkaPliku)
            VALUES ($wpisId, $nazwaPliku, $sciezkaPliku)", polaczenie);

        komenda.Parameters.AddWithValue("$wpisId", wpisId);
        komenda.Parameters.AddWithValue("$nazwaPliku", nazwaPliku);
        komenda.Parameters.AddWithValue("$sciezkaPliku", sciezkaPliku);
        komenda.ExecuteNonQuery();
    }

    public static List<Zalacznik> PobierzZalaczniki(int wpisId)
    {
        var zalaczniki = new List<Zalacznik>();

        using var polaczenie = new SqliteConnection(TekstPolaczenia);
        polaczenie.Open();

        using var komenda = new SqliteCommand(@"
            SELECT Id, WpisId, NazwaPliku, SciezkaPliku
            FROM Zalaczniki
            WHERE WpisId = $wpisId", polaczenie);

        komenda.Parameters.AddWithValue("$wpisId", wpisId);
        using var czytnik = komenda.ExecuteReader();

        while (czytnik.Read())
        {
            zalaczniki.Add(new Zalacznik
            {
                Id = czytnik.GetInt32(0),
                WpisId = czytnik.GetInt32(1),
                NazwaPliku = czytnik.GetString(2),
                SciezkaPliku = czytnik.GetString(3)
            });
        }

        return zalaczniki;
    }
}
