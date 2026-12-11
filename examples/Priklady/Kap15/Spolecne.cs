// Společná data ukázek kapitoly „Kolekce a LINQ“.
// LINQ ukázky v kapitole navazují na stejný seznam studentů.
namespace Kap15;

record Student(string Jmeno, int Vek, double Prumer);

static class Data
{
    public static List<Student> Studenti() => new()
    {
        new("Eva", 20, 1.3),
        new("Jan", 22, 2.0),
        new("Petr", 21, 1.8),
        new("Anna", 20, 1.1)
    };
}
