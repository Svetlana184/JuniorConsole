int[] arr1 = {1, 2, 3, 4, 5};

Console.WriteLine(arr1.Length); //длина массива

Console.WriteLine(arr1[0]); //1
Console.WriteLine(arr1[1]); //2
Console.WriteLine(arr1[2]); //3
Console.WriteLine(arr1[3]); //4
Console.WriteLine(arr1[4]); //5

//Console.WriteLine(arr1[22]); //ошибка, выход за пределы массива

Console.WriteLine(arr1[arr1.Length - 1]); //последний элемент массива

int[] arr2 = new int[5]; //создание массива на 5 элементов 



foreach (int number in arr1)
{
    Console.WriteLine(number);
};

foreach (int number in arr2)
{
    Console.WriteLine(number);
};

for (int i = 0; i < arr1.Length; i++)
{
    arr1[i] = arr1[i] * 2;
    Console.WriteLine(arr1[i]);
};


string[] strings = { "монитор", "клавиатура", "мышка", "наушники", "компьютер", "видеокарта", "аудио система", "принтер", "сканер" };


