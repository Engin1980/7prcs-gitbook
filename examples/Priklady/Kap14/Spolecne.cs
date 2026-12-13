// Společné typy ukázek kapitoly „Specifické konstrukce C#“.
// Několik ukázek v kapitole navazuje na jednoduchou třídu Person a dvojici Animal/Dog.
namespace Kap14;

class Person
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
}

class Animal
{
    public string Name { get; set; } = "";
}

class Dog : Animal { }
