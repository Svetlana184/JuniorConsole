Console.WriteLine("Введите имя:");
string name = Console.ReadLine();

//интерполяция
Console.WriteLine($"ваше имя: {name}");

Console.WriteLine("ваше имя: " + name);

double firstDigit = 5;
Console.WriteLine("Введите множитель:");
int secondDigit = int.Parse(Console.ReadLine());

Console.WriteLine($"{firstDigit / secondDigit:N2}");

bool a = firstDigit >= secondDigit;
Console.WriteLine(a);


var someVar = "string";
