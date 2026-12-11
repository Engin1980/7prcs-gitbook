// Ukázka z kapitoly „Datový typ String“, oddíl „Neměnnost typu String, StringBuilder“
// Zdroj: datove-typy/string/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap08.Priklad13;

public static class Priklad
{
    public const string Popis = "Neměnnost typu String, StringBuilder (README.md)";

    public static async Task Spustit()
    {
        string s = "ahoj";
        s.ToUpper();                 // výsledek se zahodí, s zůstává "ahoj"
        s = s.ToUpper();             // správně, s je teď "AHOJ"
    }
}
