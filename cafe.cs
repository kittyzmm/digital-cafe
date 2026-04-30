using System;
 
class Program
{
    static string[] dishes = { "Кофе", "Чай", "Сэндвич", "Салат", "Суп" };
    static int[] prices = { 100, 80, 250, 200, 180 };
 
    static int[] order = new int[10];
    static int orderCount = 0;
 
    static void Main()
    {
        string input;
        bool running = true;
 
        Console.WriteLine("Добро пожаловать в Цифровое Кафе!");
 
        while (running)
        {
            ShowMenu();
            int choice = GetUserInput();
 
            if (choice != -1)
            {
                AddToOrder(choice);
            }
 
            Console.WriteLine("Желаете что-то еще? (да/нет)");
            input = Console.ReadLine();
 
            if (input.ToLower() != "да")
            {
                running = false;
            }
        }
 
        PrintReceipt();
    }
 
    static void ShowMenu()
    {
        Console.WriteLine("\nМеню:");
        for (int i = 0; i < dishes.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {dishes[i]} - {prices[i]} руб.");
        }
    }
 
    static int GetUserInput()
    {
        Console.WriteLine("Введите номер блюда или название:");
        string input = Console.ReadLine();
 
        int index;
 
        if (int.TryParse(input, out index))
        {
            if (index >= 1 && index <= dishes.Length)
            {
                return index - 1;
            }
        }
        else
        {
            for (int i = 0; i < dishes.Length; i++)
            {
                if (dishes[i].ToLower() == input.ToLower())
                {
                    return i;
                }
            }
        }
 
        Console.WriteLine("Некорректный ввод.");
        return -1;
    }
 
    static void AddToOrder(int index)
    {
        if (orderCount < order.Length)
        {
            order[orderCount] = index;
            orderCount++;
            Console.WriteLine($"{dishes[index]} добавлен в заказ.");
        }
        else
        {
            Console.WriteLine("Корзина заполнена.");
        }
    }
 
    static void PrintReceipt()
    {
        Console.WriteLine("\nЧек:");
        int total = 0;
 
        for (int i = 0; i < orderCount; i++)
        {
            int idx = order[i];
            Console.WriteLine($"{dishes[idx]} - {prices[idx]} руб.");
            total += prices[idx];
        }
 
        Console.WriteLine($"Итого: {total} руб.");
    }
}
