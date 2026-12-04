Console.WriteLine("Введите возраст:");
int age = int.Parse(Console.ReadLine());

//Тернарный оператор
Console.WriteLine(age > 18 ? "Вы совершеннолетний" : "Вы несовершеннолетний");
Console.WriteLine(age > 18 ? "Вы совершеннолетний" : age > 0 ? "Вы несовершеннолетний" : "Некорректный возраст");

// if - else
//if (age >= 18)
//{
//    Console.WriteLine("Вы совершеннолетний");
//}
//else if (age < 0)
//{
//    Console.WriteLine("Некорректный возраст");
//}
//else
//{
//    Console.WriteLine("Вы несовершеннолетний");
//};

//switch
//Console.WriteLine("Введите номер дня недели:");
//int number = int.Parse(Console.ReadLine());
//switch (number)
//{
//    case 1:
//        Console.WriteLine("Понедельник");
//        break;
//    case 2:
//        Console.WriteLine("Вторник");
//        break;
//    case 3:
//        Console.WriteLine("Среда");
//        break;
//    case 4:
//        Console.WriteLine("Четверг");
//        break;
//    case 5:
//        Console.WriteLine("Пятница");
//        break;
//    case 6:
//        Console.WriteLine("Суббота");
//        break;
//    case 7:
//    case 0:
//        Console.WriteLine("Воскресенье");
//        break;
//    default:
//        Console.WriteLine("Некорректный номер дня недели");
//        break;
//};
