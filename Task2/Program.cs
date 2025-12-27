using Task2;

Console.Write("Enter the dog name: ");
string? name = Console.ReadLine();

var dog1 = new Dog();
dog1.SetName(name!);

Console.WriteLine(dog1.Name);
dog1.Eat();


