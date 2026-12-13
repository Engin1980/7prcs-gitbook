// Ukázka z kapitoly „Výjimky“, oddíl „Vytvoření vlastní výjimky“
// Zdroj: techniky/vyjimky/README.md
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap13.Priklad05;

class InsufficientFundsException : Exception
{
    public decimal Missing { get; }

    public InsufficientFundsException(decimal missing)
        : base($"Na účtu chybí {missing} Kč.")
    {
        Missing = missing;
    }
}

class Account
{
    public decimal Balance { get; private set; } = 500;

    public void Withdraw(decimal amount)
    {
        if (amount > Balance)
            throw new InsufficientFundsException(amount - Balance);
        Balance -= amount;
    }
}

public static class Priklad
{
    public const string Popis = "Vytvoření vlastní výjimky (README.md)";

    public static async Task Spustit()
    {
        try
        {
            new Account().Withdraw(800);
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine(ex.Message);   // Na účtu chybí 300 Kč.
        }
    }
}
