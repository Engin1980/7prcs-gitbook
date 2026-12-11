// Ukázka z kapitoly „Asynchronní programování“, oddíl „SynchronizationContext“
// Zdroj: techniky/asynchronni-programovani/asynchronni-programovani-rozsireni.md
//
// V kapitole je ukázka obslužné metody tlačítka ve WinForms. Konzolový projekt
// WinForms nepoužívá, proto je ovládací prvek nahrazen jednoduchou třídou.

namespace Kap17.Priklad11;

class Popisek
{
    public string Text { get; set; } = "";
}

public static class Priklad
{
    public const string Popis = "SynchronizationContext (asynchronni-programovani-rozsireni.md)";

    private static readonly Popisek popisek = new();

    // v obslužné metodě tlačítka ve WinForms
    private static async Task Button_Click(object? sender, EventArgs e)
    {
        string text = await File.ReadAllTextAsync("data.txt");
        popisek.Text = text;     // ve WinForms bychom byli zpět na vlákně UI
    }

    public static async Task Spustit()
    {
        File.WriteAllText("data.txt", "Obsah souboru");
        await Button_Click(null, EventArgs.Empty);
        Console.WriteLine(popisek.Text);
    }
}
