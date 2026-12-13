Console.WriteLine("Здравствуйте! Я учебный бот.");
Console.WriteLine("Доступные команды: /start, /help, /info, /echo, /addtask, /showtasks, /removetask, /exit");
Console.WriteLine();

string userName = null;
List<string> tasks = new List<string>();
bool isRunning = true;

while (isRunning)
{
    Console.Write("> ");
    string input = Console.ReadLine();

    if (input == "/start")
    {
        Console.Write("Как вас зовут? ");
        userName = Console.ReadLine();
        Console.WriteLine($"Приятно познакомиться, {userName}! Чем могу помочь?");
    }
    else if (input == "/help")
    {
        ShowHelp(userName);
    }
    else if (input == "/info")
    {
        ShowInfo(userName);
    }
    else if (input.StartsWith("/echo"))
    {
        ShowEcho(input, userName);
    }
    else if (input == "/addtask")
    {
        AddTask(tasks);
    }
    else if (input == "/showtasks")
    {
        ShowTasks(tasks);
    }
    else if (input == "/removetask")
    {
        RemoveTask(tasks);
    }
    else if (input == "/exit")
    {
        Console.WriteLine(userName != null ? $"До встречи, {userName}!" : "До встречи!");
        isRunning = false;
    }
    else
    {
        Console.WriteLine(userName != null
            ? $"{userName}, я не знаю такой команды. Попробуйте /help."
            : "Я не знаю такой команды. Попробуйте /help.");
    }

    Console.WriteLine();
}

void ShowHelp(string userName)
{
    Console.WriteLine(userName != null ? $"{userName}, вот что я умею:" : "Вот что я умею:");

    Console.WriteLine("/start - представиться");
    Console.WriteLine("/help  - эта справка");
    Console.WriteLine("/info  - информация о программе");
    Console.WriteLine("/echo <текст> - повторить текст (доступно после /start)");
    Console.WriteLine("/addtask - добавить задачу");
    Console.WriteLine("/showtasks - показать список задач");
    Console.WriteLine("/removetask - удалить задачу по номеру");
    Console.WriteLine("/exit  - выйти");
}

void ShowInfo(string userName)
{
    Console.WriteLine(userName != null ? $"{userName}, информация о программе:" : "Информация о программе:");

    Console.WriteLine("Версия: 1.1");
    Console.WriteLine("Дата создания: 29.09.2026");
    Console.WriteLine("Автор: Мария");
}

void ShowEcho(string input, string userName)
{
    if (userName == null)
    {
        Console.WriteLine("Сначала введите /start, чтобы я знал, как к вам обращаться.");
        return;
    }

    if (input == "/echo" || input == "/echo ")
    {
        Console.WriteLine($"{userName}, после /echo нужно написать текст. Например: /echo Привет");
        return;
    }

    string text = input.Substring(6); // "/echo " — 6 символов
    Console.WriteLine($"{userName}, вы написали: {text}");
}

void AddTask(List<string> tasks)
{
    Console.Write("Пожалуйста, введите описание задачи: ");
    string description = Console.ReadLine();

    if (description == null || description == "")
    {
        Console.WriteLine("Описание задачи не может быть пустым.");
        return;
    }

    tasks.Add(description);
    Console.WriteLine($"Задача \"{description}\" добавлена.");
}

void ShowTasks(List<string> tasks)
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("Список задач пуст.");
        return;
    }

    Console.WriteLine("Вот ваш список задач:");
    for (int i = 0; i < tasks.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {tasks[i]}");
    }
}

void RemoveTask(List<string> tasks)
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("Список задач пуст, удалять нечего.");
        return;
    }

    Console.WriteLine("Вот ваш список задач:");
    for (int i = 0; i < tasks.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {tasks[i]}");
    }

    Console.Write("Введите номер задачи для удаления: ");
    string inputNumber = Console.ReadLine();

    int number;
    try
    {
        number = int.Parse(inputNumber);
    }
    catch (FormatException)
    {
        Console.WriteLine("Нужно ввести число. Попробуйте ещё раз.");
        return;
    }

    if (number < 1 || number > tasks.Count)
    {
        Console.WriteLine($"Задачи с номером {number} нет. Введите число от 1 до {tasks.Count}.");
        return;
    }

    string removed = tasks[number - 1];
    tasks.RemoveAt(number - 1);
    Console.WriteLine($"Задача \"{removed}\" удалена.");
}