Console.WriteLine("Введите число:");
int n = int.Parse(Console.ReadLine()); //3

//while(n > 0)
//{
//    Console.WriteLine(n);
//    n = n-1;
//};

//do 
//{ 
//   Console.WriteLine(n);
//    n = n + 1;
//} 
//while (n < 4);


for (int i = 0; i < n;) 
{ 
    if (i == 10)
    {
        Console.WriteLine("i = 10, выход из цикла");
        break;
    }
    Console.WriteLine("Hi");
    i = i + 2;
};

Console.WriteLine("");
for (int i = 0; i < n; i++)
{
    if (i == 10)
    {
        Console.WriteLine("i = 10, скип");
        continue;
    }
    Console.WriteLine("Hi");
};