using Task3;


Console.Write("Enter the title of the book: ");
string title = Console.ReadLine()!;

Console.Write("Enter the author of the book: ");
string author = Console.ReadLine()!;





var book1 = new Book();

book1.SetTitle(title);
book1.SetAuthor(author);

book1.Read();
book1.Borrow();
book1.ReturnBook();