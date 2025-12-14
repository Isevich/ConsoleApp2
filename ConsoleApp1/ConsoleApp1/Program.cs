using System;
using System.Collections.Generic;

class Program
{
    struct order
    {
        public string Title;
        public string Author;
        public double Price;
        public int Quantity;

        public order(string title, string author, double price, int quantity)
        {
            Title = title;
            Author = author;
            Price = price;
            Quantity = quantity;
        }
    }

    static List<order> books = new List<order>();
    static string correctLogin = "admin";
    static string correctPassword = "12345";

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        if (!Login())
            return;

        books.Add(new order("Маргарита", "Піцца", 250, 400));
        books.Add(new order("Поло", "Піцца", 220, 400));
        books.Add(new order("Поло люкс", "Піцца", 280, 400));
        books.Add(new order("Мисливська", "Піцца", 300, 400));
        books.Add(new order("4 Сира", "Піцца", 300, 400));

        ShowIntro();

        while (true)
        {
            MainMenu();
        }
    }

    static bool Login()
    {
        int attempts = 3;
        do
        {
            Console.Clear();
            Console.WriteLine($"Залишилось спроб: {attempts}");
            Console.Write("Логін: ");
            string login = Console.ReadLine();
            Console.Write("Пароль: ");
            string pass = Console.ReadLine();

            if (login == correctLogin && pass == correctPassword)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Вхід успішний!");
                Console.ResetColor();
                Console.ReadKey();
                return true;
            }
            else
            {
                attempts--;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Невірно! Спробуйте ще раз.");
                Console.ResetColor();
                Console.ReadKey();
            }
        } while (attempts > 0);

        Console.WriteLine("Доступ заборонено!");
        Console.ReadKey();
        return false;
    }

    static void ShowIntro()
    {
        Console.ForegroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("===========================================");
        Console.WriteLine("====== Ласкаво просимо до Pizza House ======");
        Console.WriteLine("===========================================");
        Console.ResetColor();
        Console.ReadKey();
    }

    static void MainMenu()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\nГоловне меню:");
        Console.WriteLine("1. Піцци");
        Console.WriteLine("2. Клієнти (у розробці)");
        Console.WriteLine("3. Замовлення");
        Console.WriteLine("4. Пошук піцци");
        Console.WriteLine("5. Статистика");
        Console.WriteLine("6. Вихід");
        Console.ResetColor();

        int choice = (int)GetNumber("Виберіть пункт меню: ");

        switch (choice)
        {
            case 1: BooksMenu(); break;
            case 2: Console.WriteLine("Клієнти — у розробці..."); Console.ReadKey(); break;
            case 3: OrderMenu(); break;
            case 4: SearchBook(); break;
            case 5: ShowStatistics(); break;
            case 6: Environment.Exit(0); break;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Неправильний вибір!");
                Console.ResetColor();
                Console.ReadKey();
                break;
        }
    }

    static void BooksMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("========= МЕНЮ ПІЦЦИ =========");
            Console.WriteLine("1. Додати піццу");
            Console.WriteLine("2. Додати багато піц");
            Console.WriteLine("3. Переглянути (таблиця)");
            Console.WriteLine("4. Сортування");
            Console.WriteLine("5. Видалити піццу");
            Console.WriteLine("6. Повернутись");

            int ch = (int)GetNumber("Виберіть: ");

            if (ch == 1) AddBook();
            else if (ch == 2) AddMultipleBooks();
            else if (ch == 3) ShowAllBooksTable();
            else if (ch == 4) SortMenu();
            else if (ch == 5) DeleteBook();
            else if (ch == 6) return;
        }
    }

    static void AddBook()
    {
        Console.Clear();
        Console.Write("Назва Піцци: ");
        string title = Console.ReadLine();
        Console.Write("Категорія: ");
        string author = Console.ReadLine();
        double price = GetNumber("Ціна (грн): ");
        int qty = (int)GetNumber("Кількість: ");

        books.Add(new order(title, author, price, qty));
        Console.WriteLine("Піццу додано!");
        Console.ReadKey();
    }

    static void AddMultipleBooks()
    {
        Console.Clear();
        int count = (int)GetNumber("Скільки піц додаємо? ");

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"\nПіцца #{i + 1}");
            Console.Write("Назва: ");
            string title = Console.ReadLine();
            Console.Write("Категорія: ");
            string author = Console.ReadLine();
            double price = GetNumber("Ціна: ");
            int qty = (int)GetNumber("Кількість: ");

            books.Add(new order(title, author, price, qty));
        }

        Console.WriteLine("Усі піцци додані!");
        Console.ReadKey();
    }

    static void ShowAllBooksTable()
    {
        Console.Clear();

        if (books.Count == 0)
        {
            Console.WriteLine("Немає піци.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("№ | Назва | Категорія | Ціна | К-сть");
        Console.WriteLine("--------------------------------------");

        for (int i = 0; i < books.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {books[i].Title} | {books[i].Author} | {books[i].Price} | {books[i].Quantity}");
        }

        Console.ReadKey();
    }

    static void DeleteBook()
    {
        ShowAllBooksTable();
        int id = (int)GetNumber("Введіть номер піцци: ") - 1;

        if (id < 0 || id >= books.Count)
        {
            Console.WriteLine("Невірний індекс!");
        }
        else
        {
            books.RemoveAt(id);
            Console.WriteLine("Піццу видалено.");
        }
        Console.ReadKey();
    }

    static void SortMenu()
    {
        Console.Clear();
        Console.WriteLine("1. За назвою");
        Console.WriteLine("2. За ціною");
        Console.WriteLine("3. Bubble Sort");
        Console.WriteLine("4. Назад");

        int ch = (int)GetNumber("Виберіть: ");

        if (ch == 1) SortByTitle();
        else if (ch == 2) SortByPrice();
        else if (ch == 3) BubbleSort();
    }

    static void SortByTitle()
    {
        for (int i = 0; i < books.Count - 1; i++)
            for (int j = i + 1; j < books.Count; j++)
                if (string.Compare(books[i].Title, books[j].Title) > 0)
                {
                    var t = books[i];
                    books[i] = books[j];
                    books[j] = t;
                }
    }

    static void SortByPrice()
    {
        for (int i = 0; i < books.Count - 1; i++)
            for (int j = i + 1; j < books.Count; j++)
                if (books[i].Price > books[j].Price)
                {
                    var t = books[i];
                    books[i] = books[j];
                    books[j] = t;
                }
    }

    static void BubbleSort()
    {
        for (int i = 0; i < books.Count - 1; i++)
            for (int j = 0; j < books.Count - i - 1; j++)
                if (books[j].Price > books[j + 1].Price)
                {
                    var t = books[j];
                    books[j] = books[j + 1];
                    books[j + 1] = t;
                }
    }

    static void SearchBook()
    {
        Console.Clear();
        Console.Write("Введіть назву: ");
        string q = Console.ReadLine().ToLower();

        bool found = false;
        foreach (var b in books)
        {
            if (b.Title.ToLower().Contains(q))
            {
                Console.WriteLine($"{b.Title} — {b.Price} грн");
                found = true;
            }
        }

        if (!found) Console.WriteLine("Нічого не знайдено.");
        Console.ReadKey();
    }

    static void ShowStatistics()
    {
        Console.Clear();

        double sum = 0, min = books[0].Price, max = books[0].Price;

        foreach (var b in books)
        {
            sum += b.Price;
            if (b.Price < min) min = b.Price;
            if (b.Price > max) max = b.Price;
        }

        Console.WriteLine($"Кількість піц: {books.Count}");
        Console.WriteLine($"Середня ціна: {sum / books.Count}");
        Console.WriteLine($"Мін: {min} | Макс: {max}");
        Console.ReadKey();
    }

    static void OrderMenu()
    {
        Console.Clear();
        ShowAllBooksTable();
        double total = 0;

        for (int i = 0; i < books.Count; i++)
        {
            int qty = (int)GetNumber($"Скільки '{books[i].Title}'? ");
            if (qty > 0 && qty <= books[i].Quantity)
            {
                total += qty * books[i].Price;
                books[i] = new order(books[i].Title, books[i].Author, books[i].Price, books[i].Quantity - qty);
            }
        }

        Console.WriteLine($"До оплати: {total} грн");
        Console.ReadKey();
    }

    static double GetNumber(string prompt)
    {
        Console.Write(prompt);
        if (!double.TryParse(Console.ReadLine(), out double n) || n < 0)
        {
            Console.WriteLine("Помилка!");
            return GetNumber(prompt);
        }
        return n;
    }
}