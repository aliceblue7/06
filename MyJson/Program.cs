using MyJson;
using Newtonsoft.Json;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

string filePath = "abonents.json";

while (true)
{
    Console.WriteLine("\nМеню:");
    Console.WriteLine("0. Вихід");
    Console.WriteLine("1. Додати абонент");
    Console.WriteLine("2. Показати усіх абонентів");
    Console.Write("-> ");

    string? choice = Console.ReadLine();

    if (choice == "0") break;

    switch (choice)
    {
        case "1":
            AddAbonent(filePath);
            break;
        case "2":
            ShowAllAbonents(filePath);
            break;
        default:
            Console.WriteLine("Невірний вибір!");
            break;
    }
}

static void AddAbonent(string path)
{
    List<MyAbonent> list = LoadData(path);

    MyAbonent newAbonent = new MyAbonent();
    Console.Write("Прізвище: "); newAbonent.FirstName = Console.ReadLine() ?? "";
    Console.Write("Ім'я: "); newAbonent.LastName = Console.ReadLine() ?? "";
    Console.Write("По батькові: "); newAbonent.SecondName = Console.ReadLine() ?? "";
    Console.Write("Телефон: "); newAbonent.Phone = Console.ReadLine() ?? "";

    list.Add(newAbonent);
    string json = JsonConvert.SerializeObject(list, Formatting.Indented);
    File.WriteAllText(path, json, Encoding.UTF8);

    Console.WriteLine("Абонента додано!");
}

static void ShowAllAbonents(string path)
{
    List<MyAbonent> list = LoadData(path);

    if (list.Count == 0)
    {
        Console.WriteLine("Список порожній.");
        return;
    }

    Console.WriteLine("\n---- Список абонентів ----");
    foreach (var a in list)
    {
        Console.WriteLine($"{a.FirstName} {a.LastName} {a.SecondName} - {a.Phone}");
    }
}

static List<MyAbonent> LoadData(string path)
{
    if (!File.Exists(path)) return new List<MyAbonent>();

    try
    {
        string jsonRead = File.ReadAllText(path, Encoding.UTF8);
        return JsonConvert.DeserializeObject<List<MyAbonent>>(jsonRead) ?? new List<MyAbonent>();
    }
    catch
    {
        return new List<MyAbonent>();
    }
}