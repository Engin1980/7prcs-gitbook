// Ukázka z kapitoly „Datové typy v C#“, oddíl „Vlastnosti, getter a setter“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap04.Priklad11;

class Rectangle
{
    public double Width { get; }                 // jen pro čtení
    public double Height { get; }
    public double Area => Width * Height;        // vypočtená, nemá pole

    public double Password { set { /* uložíme hash */ } }   // jen pro zápis (výjimečné)

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }
}

public static class Priklad
{
    public const string Popis = "Vlastnosti, getter a setter";

    public static async Task Spustit()
    {

    }
}
