namespace Lab12;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Dane.BazaDanych.Inicjalizuj();
        Application.Run(new Form1());
    }
}
