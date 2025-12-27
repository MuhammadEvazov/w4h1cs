using System;

namespace Task3;

public class Book : AbstractBook, IBorowable
{
    public void Borrow()
    {
        Console.WriteLine($"The book {Title} by {Author} is borrowed");
    }

    public void ReturnBook()
    {
        Console.WriteLine($"The borrowed book {Title} by {Author} returned");
    }
}
