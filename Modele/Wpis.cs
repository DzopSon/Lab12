namespace Lab12.Modele;

public class Wpis
{
    public int Id { get; set; }
    public int SesjaId { get; set; }
    public string Tresc { get; set; } = string.Empty;
    public DateTime DataUtworzenia { get; set; }
}
