using System.Collections;
using System.Xml;

namespace tools;

class Program
{
    static void Main()
    {
        string choice = "";
        NPTCommands commands = new NPTCommands();
        Console.Write("Выберите действие:\n1. Показать все запомненные вашим ПК WI-FI сети.\n2. Получить данные запомненной WI-FI сети по её имени.\n3. Выйти.\nВведите свой выбор: ");
        choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                string output = commands.PrintAll();
                Console.WriteLine(output);
                break;
            case "2":
                string name_wifi = "";
                Console.Write("Введите имя сети (полученное например из функции показать все): ");
                name_wifi = Console.ReadLine();
                string output_by_name = commands.PrintInfo(name_wifi);
                Console.WriteLine(output_by_name);
                break;
            case "3":
                break;
            default:
                break;
        }
    }
}