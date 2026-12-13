// Společná data ukázek kapitoly „Kolekce a LINQ“.
// LINQ ukázky v kapitole navazují na stejný seznam studentů.
namespace Kap15;

record Student(string Name, int Age, double Average);

static class Data
{
    public static List<Student> Students() => new()
    {
        new("Eva", 20, 1.3),
        new("Jan", 22, 2.0),
        new("Petr", 21, 1.8),
        new("Anna", 20, 1.1)
    };
}
