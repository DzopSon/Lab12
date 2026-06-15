namespace Lab12.Modele;

public class Sesja
{
    public int Id { get; set; }
    public string Tytul { get; set; } = string.Empty;
    public DateTime DataUtworzenia { get; set; }

    public override string ToString()
    {
        return $"{Tytul} ({DataUtworzenia:yyyy-MM-dd HH:mm})";
    }
}
