using System;

namespace Task2;

public class Dog : Animal
{
    public override void Eat()
    {
        Console.WriteLine($"The dog {Name} is eating");
    }
}
