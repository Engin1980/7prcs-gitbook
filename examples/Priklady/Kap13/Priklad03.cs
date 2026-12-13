// Ukázka z kapitoly „Výjimky“, oddíl „Zpracování výjimek“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad03;

static class Log
{
    public static void WriteError(string message) => Console.Error.WriteLine(message);
}

public static class Priklad
{
    public const string Popis = "Zpracování výjimek";

    public static async Task Spustit()
    {
        static void Process() { }   // zástupná metoda, která může vyvolat výjimku
        
        // špatně: chyba zmizí beze stopy
        try { Process(); }
        catch (Exception) { }

        // lépe: zachytíme konkrétní chybu a reagujeme na ni
        try { Process(); }
        catch (IOException ex)
        {
            Log.WriteError($"Chyba při práci se souborem: {ex.Message}");
        }
    }
}
