// Ukázka z kapitoly „Specifické konstrukce C#“, oddíl „Omezení generických typů (where)“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap14.Priklad29;

public static class Priklad
{
    public const string Popis = "Omezení generických typů (where)";

    public static async Task Spustit()
    {
        // class a struct: omezení na druh typu
        static void Print<T>(T value) where T : class
        {
            Console.WriteLine(value?.ToString() ?? "null");   // T může být null
        }

        static T? GetOrDefault<T>(T? value, T defaultValue) where T : struct
        {
            return value ?? defaultValue;      // T? je Nullable<T>, dává smysl jen u struktur
        }

        // new(): můžeme vytvořit instanci pomocí new T()
        static T CreateNew<T>() where T : new()
        {
            return new T();
        }

        // omezení na třídu: můžeme volat její členy
        static void Introduce<T>(T animal) where T : Animal
        {
            Console.WriteLine(animal.Name);
        }

        // více omezení najednou, oddělených čárkou; new() musí být poslední
        static T Create<T>() where T : Animal, IComparable<T>, new()
        {
            return new T();
        }

        var list = CreateNew<List<int>>();        // List<int> má bezparametrický konstruktor
        Console.WriteLine(GetOrDefault<int>(null, 5));   // 5
    }
}
