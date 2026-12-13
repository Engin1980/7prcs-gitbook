// Ukázka z kapitoly „Asynchronní programování“, oddíl „IAsyncEnumerable<T> a await foreach“
using System.Globalization;
using System.Text;
using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Kap17.Priklad17;

public static class Priklad
{
    public const string Popis = "IAsyncEnumerable<T> a await foreach";

    public static async Task Spustit()
    {
        static async Task<(string Address, string Text)> DownloadAsync(HttpClient client, string address)
        {
            string text = await client.GetStringAsync(address);
            return (address, text);
        }

        static async IAsyncEnumerable<(string Address, string Text)> DownloadAllAsync(IEnumerable<string> addresses, int maximum)
        {
            using var client = new HttpClient();
            var tasks = addresses.Select(a => DownloadAsync(client, a)).ToList();
            int count = 0;

            while (tasks.Count > 0)
            {
                if (count >= maximum)
                {
                    yield break;                         // předčasný konec posloupnosti
                }

                Task<(string Address, string Text)> completed = await Task.WhenAny(tasks);
                tasks.Remove(completed);
                count++;
                yield return await completed;               // předáme další hotovou stránku
            }
        }

        var addresses = new[]
        {
            "https://example.com", "https://www.microsoft.com", "https://learn.microsoft.com",
            "https://dotnet.microsoft.com", "https://www.wikipedia.org"
        };

        int position = 0;
        await foreach (var (address, text) in DownloadAllAsync(addresses, maximum: 5))
        {
            position++;
            await File.WriteAllTextAsync($"stranka{position}.html", text);
            Console.WriteLine($"{position}. uloženo: {address} ({text.Length} znaků)");
        }
    }
}
