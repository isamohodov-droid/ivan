using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    // Един и същ номер свързва титуляря и наличността.
    static Dictionary<string, string> owners = new Dictionary<string, string>();
    static Dictionary<string, decimal> balances = new Dictionary<string, decimal>();
    static int nextAccountNumber = 1;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.Unicode;
        LoadSampleData();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Банков симулатор ===");
            Console.WriteLine("1. Откриване на сметка");
            Console.WriteLine("2. Внасяне на пари");
            Console.WriteLine("3. Теглене на пари");
            Console.WriteLine("4. Закриване на сметка");
            Console.WriteLine("5. Показване на всички сметки");
            Console.WriteLine("0. Изход");
            Console.Write("Избор: ");
            string choice = (Console.ReadLine() ?? "").Trim();

            switch (choice)
            {
                case "1": OpenAccount(); break;
                case "2": Deposit(); break;
                case "3": Withdraw(); break;
                case "4": CloseAccount(); break;
                case "5": ShowAll(); break;
                case "0": return;
                default: Console.WriteLine("Невалиден избор."); break;
            }
        }
    }

    static void LoadSampleData()
    {
        AddAccount("Иван Петров", 500m);
        AddAccount("Мария Иванова", 1200m);
        AddAccount("Георги Димитров", 250m);
        AddAccount("Елена Николова", 0m);
        AddAccount("Петър Стоянов", 800m);
    }

    // Генерира уникален номер, който не се използва повторно след закриване.
    static string AddAccount(string owner, decimal balance)
    {
        string number = $"BG{nextAccountNumber:D3}";
        nextAccountNumber++;
        owners.Add(number, owner);
        balances.Add(number, balance);
        return number;
    }

    static void OpenAccount()
    {
        Console.Write("Име на титуляр: ");
        string owner = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(owner))
        {
            Console.WriteLine("Името не може да бъде празно.");
            return;
        }

        string number = AddAccount(owner, 0m);
        Console.WriteLine($"Сметка {number} е открита с наличност 0.00 €.");
    }

    static void ShowAll()
    {
        if (owners.Count == 0)
        {
            Console.WriteLine("Няма открити сметки.");
            return;
        }

        Console.WriteLine("=== Всички сметки ===");
        foreach (string number in owners.Keys)
        {
            Console.WriteLine($"{number} | {owners[number]} | {balances[number]:F2} €");
        }
    }

    static bool ReadAccountNumber(out string number)
    {
        number = "";
        if (owners.Count == 0)
        {
            Console.WriteLine("Няма открити сметки.");
            return false;
        }

        ShowAll();
        Console.Write("Номер на сметка: ");
        number = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
        if (!owners.ContainsKey(number))
        {
            Console.WriteLine("Няма такава сметка.");
            return false;
        }
        return true;
    }

    static bool ReadAmount(out decimal amount)
    {
        Console.Write("Сума в евро: ");
        string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
        if (!decimal.TryParse(input, System.Globalization.NumberStyles.AllowLeadingSign |
            System.Globalization.NumberStyles.AllowDecimalPoint,
            System.Globalization.CultureInfo.InvariantCulture, out amount) || amount <= 0m)
        {
            Console.WriteLine("Въведете положителна сума.");
            return false;
        }
        if (decimal.Round(amount, 2) != amount)
        {
            Console.WriteLine("Сумата трябва да има най-много два знака след десетичния разделител.");
            return false;
        }
        return true;
    }

    static void Deposit()
    {
        if (!ReadAccountNumber(out string number)) return;
        if (!ReadAmount(out decimal amount)) return;

        if (amount > decimal.MaxValue - balances[number])
        {
            Console.WriteLine("Сумата е прекалено голяма.");
            return;
        }

        balances[number] += amount;
        Console.WriteLine($"Успешно внасяне. Наличност: {balances[number]:F2} €.");
    }

    static void Withdraw()
    {
        if (!ReadAccountNumber(out string number)) return;
        if (!ReadAmount(out decimal amount)) return;

        if (amount > balances[number])
        {
            Console.WriteLine("Недостатъчна наличност.");
            return;
        }

        balances[number] -= amount;
        Console.WriteLine($"Успешно теглене. Наличност: {balances[number]:F2} €.");
    }

    static void CloseAccount()
    {
        if (!ReadAccountNumber(out string number)) return;

        if (balances[number] != 0m)
        {
            Console.WriteLine("Не може да закриете сметка с наличност.");
            return;
        }

        owners.Remove(number);
        balances.Remove(number);
        Console.WriteLine($"Сметка {number} е закрита.");
    }
}
