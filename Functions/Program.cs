Console.WriteLine(Square(5));
PrintSquare(10);

int Square(int number)
{
    int square = number * number;
    return square;
};

void PrintSquare(int number)
{
    int square = number * number;
    Console.WriteLine($"Square of {number} is {square}");
    return;
};


Action PrintHello = () => Console.WriteLine("Hello");
PrintHello();