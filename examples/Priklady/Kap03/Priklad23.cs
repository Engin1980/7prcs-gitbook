// Ukázka z kapitoly „Jazyk C# a základní programové konstrukce“, oddíl „XML dokumentační komentáře“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap03.Priklad23;

public static class Priklad
{
    public const string Popis = "XML dokumentační komentáře";

    public static async Task Spustit()
    {
        /// <summary>
        /// Vypočítá obsah obdélníku.
        /// </summary>
        /// <param name="a">Délka první strany.</param>
        /// <param name="b">Délka druhé strany.</param>
        /// <returns>Content obdélníku.</returns>
        static double RectangleArea(double a, double b)
        {
            return a * b;
        }
    }
}
