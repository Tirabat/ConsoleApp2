static void Main()
{
    Task1();
    Task2();
}

static void Task1()
{
    Console.WriteLine("Введите свое имя");
    string name = Console.ReadLine();

    Console.WriteLine("Из какого вы города");
    string city = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Имя не введено");
        return;
    }

    Console.WriteLine($"Привет,{name}! Ты из {city}.");  
}

static void Task2()
{
    int a = ReadInt("Первое число: ");
    int b = ReadInt("Второе число: ");

    Console.WriteLine($"{a} + {b} = {a + b}");
    Console.WriteLine($"{a} - {b} = {a - b}");
    Console.WriteLine($"{a} * {b} = {a * b}");

    if (b == 0)
    {
        Console.WriteLine("На ноль делить нельзя");
    }
    else
    {
        Console.WriteLine($"{a} / {b} = {a / b}");
        Console.WriteLine($"{a} % {b} = {a % b}");
    }
}

static void Task4()
{
    int a = ReadInt("Первое число: ");
    int b = ReadInt("Второе число: ");

    Console.Write("Введите знак (+ - * /): ");
    string op = Console.ReadLine();

    switch (op)
    {
        case "+":
            Console.WriteLine($"{a} + {b} = {a + b}");
            break;

        case "-":
            Console.WriteLine($"{a} - {b} = {a - b}");
            break;

        case "*":
            Console.WriteLine($"{a} * {b} = {a * b}");
            break;

        case "/":
            if (b == 0)
                Console.WriteLine("На ноль делить нельзя");
            else
                Console.WriteLine($"{a} / {b} = {a / b}");
            break;

        default:
            Console.WriteLine("Неизвестная операция");
            break;
    }
}

static void Task5()
{
    int a = ReadInt("Введите число: ");

    if (a % 2 == 0)
    {
        Console.WriteLine($"Число {a} - четное, последняя цифра {Math.Abs(a % 10)}");
    }
    else
    {
        Console.WriteLine($"Число {a} - нечетное, последняя цифра {Math.Abs(a % 10)}");
    }

}

static void Task6()
{
    double a = ReadDouble("Введите свой рост в метрах: ");
    double b = ReadDouble("Введите свой вес в килограммах: ");

    if (a <= 0)
    {
        Console.WriteLine("Рост должен быть больше чем 0");
    }
    else if (b <= 0)
    {
        Console.WriteLine("Вес должен быть больше чем 0");
    }
    else
    {
        Console.WriteLine($"Твой ИМТ равен - {(b / (a * a)):F2}");
    }
}

static void Task7()
{
    Console.Write("Введите температуру в °C: ");
    string a = Console.ReadLine();

    if (double.TryParse(a, out double b))
    {
        Console.Write($"Это {b * 9 / 5 + 32}°F");
    }
    else
    {
        Console.WriteLine("Это не число");
    }
}
static int ReadInt(string question)
{
    while (true)
    {
        Console.Write(question);
        string input = Console.ReadLine();

        if (int.TryParse(input, out int number))
            return number;

        Console.WriteLine("Это не число. Давай ещё раз.");
    }
}   
static double ReadDouble(string q)
{
    while (true)
    {
        Console.Write(q);
        string dou = Console.ReadLine();

        if (double.TryParse(dou, out double number))
            return number;

        Console.WriteLine("Это не число. Давай еще раз");
    }
}

