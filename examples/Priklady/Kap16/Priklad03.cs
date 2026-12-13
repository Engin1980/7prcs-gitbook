// Ukázka z kapitoly „Delegáti a události“, oddíl „Volání delegáta“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

using Kap16.Priklad01;

namespace Kap16.Priklad03;

public static class Priklad
{
    public const string Popis = "Volání delegáta";

    public static async Task Spustit()
    {
        static int AddUp(int a, int b) => a + b;
        static int Multiply(int a, int b) => a * b;
        Operation op = AddUp;
        int x = op(3, 4);     // 7
        int y = op.Invoke(3, 4); // 7

        op = Multiply;
        x = op(3, 4); // 12
        y = op.Invoke(3, 4);  // 12
    }
}
