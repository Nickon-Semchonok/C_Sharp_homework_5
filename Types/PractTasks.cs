using System;

namespace C_Sharp_P58.Types
{
    internal class PractTasks
    {
        public void Run()
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("=== МЕНЮ ЗАВДАНЬ ===");
                Console.WriteLine("1 - Журнал (кількість співробітників, оператори та Equals)");
                Console.WriteLine("2 - Магазин (площа магазину, оператори та Equals)");
                Console.WriteLine("3 - Список книг для прочитання (індексатор, оператори)");
                Console.WriteLine("4 - TemperatureArray (температури за тиждень, середня)");
                Console.WriteLine("5 - Fraction (дроби: +, -, *, /, ==, !=, скорочення)");
                Console.WriteLine("6 - Product (товар: +, -, ==, !=, >, <, перевірка кількості)");
                Console.WriteLine("0 - Вихід");
                Console.Write("Оберіть завдання (1-6): ");
                string? choice = Console.ReadLine();

                if (choice == "1")
                {
                    RunJournalTask();
                }
                else if (choice == "2")
                {
                    RunShopTask();
                }
                else if (choice == "3")
                {
                    RunReadingListTask();
                }
                else if (choice == "4")
                {
                    RunTemperatureTask();
                }
                else if (choice == "5")
                {
                    RunFractionTask();
                }
                else if (choice == "6")
                {
                    RunProductTask();
                }
                else if (choice == "0")
                {
                    running = false;
                }
                else
                {
                    Console.WriteLine("Невірний вибір, спробуйте ще раз.");
                }
            }
        }

        private void RunJournalTask()
        {
            Console.Write("Назва першого журналу: ");
            string name1 = Console.ReadLine() ?? "";
            Console.Write("Кількість співробітників першого журналу: ");
            int.TryParse(Console.ReadLine(), out int staff1);

            Console.Write("Назва другого журналу: ");
            string name2 = Console.ReadLine() ?? "";
            Console.Write("Кількість співробітників другого журналу: ");
            int.TryParse(Console.ReadLine(), out int staff2);

            Journal j1 = new Journal(name1, staff1);
            Journal j2 = new Journal(name2, staff2);

            Console.Write("На скільки збільшити кількість співробітників першого журналу (+): ");
            if (int.TryParse(Console.ReadLine(), out int addVal))
            {
                j1 = j1 + addVal;
            }

            Console.Write("На скільки зменшити кількість співробітників першого журналу (-): ");
            if (int.TryParse(Console.ReadLine(), out int subVal))
            {
                j1 = j1 - subVal;
            }

            Console.WriteLine("Журнал 1: " + j1);
            Console.WriteLine("Журнал 2: " + j2);
            Console.WriteLine("j1 == j2: " + (j1 == j2));
            Console.WriteLine("j1 != j2: " + (j1 != j2));
            Console.WriteLine("j1 < j2: " + (j1 < j2));
            Console.WriteLine("j1 > j2: " + (j1 > j2));
            Console.WriteLine("j1.Equals(j2): " + j1.Equals(j2));
        }

        private void RunShopTask()
        {
            Console.Write("Назва першого магазину: ");
            string name1 = Console.ReadLine() ?? "";
            Console.Write("Площа першого магазину: ");
            double.TryParse(Console.ReadLine(), out double area1);

            Console.Write("Назва другого магазину: ");
            string name2 = Console.ReadLine() ?? "";
            Console.Write("Площа другого магазину: ");
            double.TryParse(Console.ReadLine(), out double area2);

            Shop s1 = new Shop(name1, area1);
            Shop s2 = new Shop(name2, area2);

            Console.Write("На скільки збільшити площу першого магазину (+): ");
            if (double.TryParse(Console.ReadLine(), out double addArea))
            {
                s1 = s1 + addArea;
            }

            Console.Write("На скільки зменшити площу першого магазину (-): ");
            if (double.TryParse(Console.ReadLine(), out double subArea))
            {
                s1 = s1 - subArea;
            }

            Console.WriteLine("Магазин 1: " + s1);
            Console.WriteLine("Магазин 2: " + s2);
            Console.WriteLine("s1 == s2: " + (s1 == s2));
            Console.WriteLine("s1 != s2: " + (s1 != s2));
            Console.WriteLine("s1 < s2: " + (s1 < s2));
            Console.WriteLine("s1 > s2: " + (s1 > s2));
            Console.WriteLine("s1.Equals(s2): " + s1.Equals(s2));
        }

        private void RunReadingListTask()
        {
            ReadingList list = new ReadingList();
            bool managing = true;

            while (managing)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Додати книгу (+)");
                Console.WriteLine("2 - Видалити книгу (-)");
                Console.WriteLine("3 - Перевірити наявність книги у списку");
                Console.WriteLine("4 - Отримати книгу за індексом");
                Console.WriteLine("5 - Показати всі книги");
                Console.WriteLine("0 - Назад у головне меню");
                Console.Write("Дія: ");
                string? act = Console.ReadLine();

                if (act == "1")
                {
                    Console.Write("Введіть назву книги: ");
                    string title = Console.ReadLine() ?? "";
                    list = list + title;
                }
                else if (act == "2")
                {
                    Console.Write("Введіть назву книги для видалення: ");
                    string title = Console.ReadLine() ?? "";
                    list = list - title;
                }
                else if (act == "3")
                {
                    Console.Write("Введіть назву книги для перевірки: ");
                    string title = Console.ReadLine() ?? "";
                    Console.WriteLine(list.ContainsBook(title) ? "Книга є у списку." : "Книги немає у списку.");
                }
                else if (act == "4")
                {
                    Console.Write("Введіть індекс (0.." + (list.Count - 1) + "): ");
                    if (int.TryParse(Console.ReadLine(), out int idx))
                    {
                        if (idx >= 0 && idx < list.Count)
                        {
                            Console.WriteLine("Книга [" + idx + "]: " + list[idx]);
                        }
                        else
                        {
                            Console.WriteLine("Невірний індекс.");
                        }
                    }
                }
                else if (act == "5")
                {
                    list.PrintAll();
                }
                else if (act == "0")
                {
                    managing = false;
                }
            }
        }

        private void RunTemperatureTask()
        {
            TemperatureArray temps = new TemperatureArray();
            string[] days = { "Понеділок", "Вівторок", "Середа", "Четвер", "П'ятниця", "Субота", "Неділя" };

            int i = 0;
            while (i < 7)
            {
                Console.Write("Температура (" + i + " - " + days[i] + "): ");
                if (double.TryParse(Console.ReadLine(), out double t))
                {
                    temps[i] = t;
                }
                i++;
            }

            Console.WriteLine("Середня температура за тиждень: " + temps.GetAverageTemperature().ToString("0.##"));

            Console.Write("Змінити температуру за індексом дня (0-6), або -1 щоб пропустити: ");
            if (int.TryParse(Console.ReadLine(), out int editIdx) && editIdx >= 0 && editIdx < 7)
            {
                Console.Write("Нове значення температури: ");
                if (double.TryParse(Console.ReadLine(), out double newTemp))
                {
                    temps[editIdx] = newTemp;
                    Console.WriteLine("Нове значення [" + editIdx + "]: " + temps[editIdx]);
                    Console.WriteLine("Оновлена середня температура: " + temps.GetAverageTemperature().ToString("0.##"));
                }
            }
        }

        private void RunFractionTask()
        {
            Console.WriteLine("Перший дріб:");
            Console.Write("Чисельник 1: ");
            int.TryParse(Console.ReadLine(), out int n1);
            Console.Write("Знаменник 1 (не 0): ");
            int.TryParse(Console.ReadLine(), out int d1);

            Console.WriteLine("Другий дріб:");
            Console.Write("Чисельник 2: ");
            int.TryParse(Console.ReadLine(), out int n2);
            Console.Write("Знаменник 2 (не 0): ");
            int.TryParse(Console.ReadLine(), out int d2);

            try
            {
                Fraction f1 = new Fraction(n1, d1);
                Fraction f2 = new Fraction(n2, d2);

                f1.Reduce();
                f2.Reduce();

                Console.WriteLine("Дріб 1 (скорочений): " + f1);
                Console.WriteLine("Дріб 2 (скорочений): " + f2);
                Console.WriteLine("f1 + f2 = " + (f1 + f2));
                Console.WriteLine("f1 - f2 = " + (f1 - f2));
                Console.WriteLine("f1 * f2 = " + (f1 * f2));
                Console.WriteLine("f1 / f2 = " + (f1 / f2));
                Console.WriteLine("f1 == f2: " + (f1 == f2));
                Console.WriteLine("f1 != f2: " + (f1 != f2));
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }

        private void RunProductTask()
        {
            Console.WriteLine("Перший товар:");
            Console.Write("Назва: ");
            string name1 = Console.ReadLine() ?? "";
            Console.Write("Кількість: ");
            int.TryParse(Console.ReadLine(), out int qty1);
            Console.Write("Ціна: ");
            decimal.TryParse(Console.ReadLine(), out decimal price1);

            Console.WriteLine("Другий товар:");
            Console.Write("Назва: ");
            string name2 = Console.ReadLine() ?? "";
            Console.Write("Кількість: ");
            int.TryParse(Console.ReadLine(), out int qty2);
            Console.Write("Ціна: ");
            decimal.TryParse(Console.ReadLine(), out decimal price2);

            try
            {
                Product p1 = new Product(name1, qty1, price1);
                Product p2 = new Product(name2, qty2, price2);

                Console.Write("На скільки збільшити кількість першого товару (+): ");
                if (int.TryParse(Console.ReadLine(), out int addQty))
                {
                    p1 = p1 + addQty;
                }

                Console.Write("На скільки зменшити кількість першого товару (-): ");
                if (int.TryParse(Console.ReadLine(), out int subQty))
                {
                    p1 = p1 - subQty;
                }

                Console.WriteLine("Товар 1: " + p1);
                Console.WriteLine("Товар 2: " + p2);
                Console.WriteLine("Ціна однакова (p1 == p2): " + (p1 == p2));
                Console.WriteLine("Ціна різна (p1 != p2): " + (p1 != p2));
                Console.WriteLine("Кількість більша (p1 > p2): " + (p1 > p2));
                Console.WriteLine("Кількість менша (p1 < p2): " + (p1 < p2));
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }
    }

    internal class Journal
    {
        private string _title;
        private int _staffCount;

        public string Title
        {
            get => _title;
            set => _title = value;
        }

        public int StaffCount
        {
            get => _staffCount;
            set => _staffCount = value < 0 ? 0 : value;
        }

        public Journal(string title, int staffCount)
        {
            _title = title;
            StaffCount = staffCount;
        }

        public static Journal operator +(Journal journal, int delta)
        {
            return new Journal(journal.Title, journal.StaffCount + delta);
        }

        public static Journal operator -(Journal journal, int delta)
        {
            return new Journal(journal.Title, journal.StaffCount - delta);
        }

        public static bool operator ==(Journal? a, Journal? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.StaffCount == b.StaffCount;
        }

        public static bool operator !=(Journal? a, Journal? b)
        {
            return !(a == b);
        }

        public static bool operator <(Journal? a, Journal? b)
        {
            if (a is null || b is null) return false;
            return a.StaffCount < b.StaffCount;
        }

        public static bool operator >(Journal? a, Journal? b)
        {
            if (a is null || b is null) return false;
            return a.StaffCount > b.StaffCount;
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Journal other) return false;
            return StaffCount == other.StaffCount;
        }

        public override int GetHashCode()
        {
            return StaffCount.GetHashCode();
        }

        public override string ToString()
        {
            return Title + " (співробітників: " + StaffCount + ")";
        }
    }

    internal class Shop
    {
        private string _name;
        private double _area;

        public string Name
        {
            get => _name;
            set => _name = value;
        }

        public double Area
        {
            get => _area;
            set => _area = value < 0 ? 0 : value;
        }

        public Shop(string name, double area)
        {
            _name = name;
            Area = area;
        }

        public static Shop operator +(Shop shop, double deltaArea)
        {
            return new Shop(shop.Name, shop.Area + deltaArea);
        }

        public static Shop operator -(Shop shop, double deltaArea)
        {
            return new Shop(shop.Name, shop.Area - deltaArea);
        }

        public static bool operator ==(Shop? a, Shop? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return Math.Abs(a.Area - b.Area) < 0.0001;
        }

        public static bool operator !=(Shop? a, Shop? b)
        {
            return !(a == b);
        }

        public static bool operator <(Shop? a, Shop? b)
        {
            if (a is null || b is null) return false;
            return a.Area < b.Area;
        }

        public static bool operator >(Shop? a, Shop? b)
        {
            if (a is null || b is null) return false;
            return a.Area > b.Area;
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Shop other) return false;
            return Math.Abs(Area - other.Area) < 0.0001;
        }

        public override int GetHashCode()
        {
            return Area.GetHashCode();
        }

        public override string ToString()
        {
            return Name + " (площа: " + Area.ToString("0.##") + " м²)";
        }
    }

    internal class ReadingList
    {
        private string[] _books = new string[100];
        private int _count;

        public int Count
        {
            get => _count;
            private set => _count = value;
        }

        public string this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                {
                    throw new IndexOutOfRangeException("Індекс поза межами списку.");
                }
                return _books[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                {
                    throw new IndexOutOfRangeException("Індекс поза межами списку.");
                }
                _books[index] = value;
            }
        }

        public bool ContainsBook(string bookTitle)
        {
            int i = 0;
            while (i < _count)
            {
                if (_books[i] == bookTitle)
                {
                    return true;
                }
                i++;
            }
            return false;
        }

        public static ReadingList operator +(ReadingList list, string bookTitle)
        {
            if (string.IsNullOrWhiteSpace(bookTitle))
            {
                Console.WriteLine("Назва книги не може бути порожньою.");
                return list;
            }

            if (list._count < list._books.Length)
            {
                list._books[list._count] = bookTitle;
                list._count++;
                Console.WriteLine("Додано: " + bookTitle);
            }
            else
            {
                Console.WriteLine("Список переповнений.");
            }
            return list;
        }

        public static ReadingList operator -(ReadingList list, string bookTitle)
        {
            int foundIndex = -1;
            int i = 0;
            while (i < list._count)
            {
                if (list._books[i] == bookTitle)
                {
                    foundIndex = i;
                    break;
                }
                i++;
            }

            if (foundIndex == -1)
            {
                Console.WriteLine("Книгу не знайдено у списку.");
                return list;
            }

            int j = foundIndex;
            while (j < list._count - 1)
            {
                list._books[j] = list._books[j + 1];
                j++;
            }
            list._books[list._count - 1] = "";
            list._count--;
            Console.WriteLine("Видалено: " + bookTitle);
            return list;
        }

        public void PrintAll()
        {
            if (_count == 0)
            {
                Console.WriteLine("Список порожній.");
                return;
            }

            int i = 0;
            while (i < _count)
            {
                Console.WriteLine(i + ": " + _books[i]);
                i++;
            }
        }
    }

    internal class TemperatureArray
    {
        private double[] _temperatures = new double[7];

        public double Monday { get; set; }
        public double Tuesday { get; set; }
        public double Wednesday { get; set; }
        public double Thursday { get; set; }
        public double Friday { get; set; }
        public double Saturday { get; set; }
        public double Sunday { get; set; }

        public double this[int index]
        {
            get
            {
                return index switch
                {
                    0 => Monday,
                    1 => Tuesday,
                    2 => Wednesday,
                    3 => Thursday,
                    4 => Friday,
                    5 => Saturday,
                    6 => Sunday,
                    _ => throw new IndexOutOfRangeException("Індекс дня тижня має бути від 0 до 6.")
                };
            }
            set
            {
                _temperatures[index] = value;
                switch (index)
                {
                    case 0: Monday = value; break;
                    case 1: Tuesday = value; break;
                    case 2: Wednesday = value; break;
                    case 3: Thursday = value; break;
                    case 4: Friday = value; break;
                    case 5: Saturday = value; break;
                    case 6: Sunday = value; break;
                    default: throw new IndexOutOfRangeException("Індекс дня тижня має бути від 0 до 6.");
                }
            }
        }

        public double GetAverageTemperature()
        {
            double sum = Monday + Tuesday + Wednesday + Thursday + Friday + Saturday + Sunday;
            return sum / 7.0;
        }
    }

    internal class Fraction
    {
        private int _numerator;
        private int _denominator;

        public int Numerator
        {
            get => _numerator;
            set => _numerator = value;
        }

        public int Denominator
        {
            get => _denominator;
            set
            {
                if (value == 0)
                {
                    throw new DivideByZeroException("Знаменник не може дорівнювати нулю.");
                }
                _denominator = value;
            }
        }

        public Fraction(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
            Reduce();
        }

        public void Reduce()
        {
            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }

            int a = Math.Abs(Numerator);
            int b = Math.Abs(Denominator);
            while (b != 0)
            {
                int temp = a % b;
                a = b;
                b = temp;
            }

            if (a > 1)
            {
                Numerator /= a;
                Denominator /= a;
            }
        }

        public static Fraction operator +(Fraction a, Fraction b)
        {
            int num = a.Numerator * b.Denominator + b.Numerator * a.Denominator;
            int den = a.Denominator * b.Denominator;
            return new Fraction(num, den);
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
            int num = a.Numerator * b.Denominator - b.Numerator * a.Denominator;
            int den = a.Denominator * b.Denominator;
            return new Fraction(num, den);
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            return new Fraction(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.Numerator == 0)
            {
                throw new DivideByZeroException("Не можна ділити на нульовий дріб.");
            }
            return new Fraction(a.Numerator * b.Denominator, a.Denominator * b.Numerator);
        }

        public static bool operator ==(Fraction? a, Fraction? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Numerator * b.Denominator == b.Numerator * a.Denominator;
        }

        public static bool operator !=(Fraction? a, Fraction? b)
        {
            return !(a == b);
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Fraction other) return false;
            return Numerator * other.Denominator == other.Numerator * Denominator;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }

        public override string ToString()
        {
            return Numerator + "/" + Denominator;
        }
    }

    internal class Product
    {
        private string _name;
        private int _quantity;
        private decimal _price;

        public string Name
        {
            get => _name;
            set => _name = value;
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Quantity), "Кількість товару не може бути від'ємною.");
                }
                _quantity = value;
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Price), "Ціна товару не може бути від'ємною.");
                }
                _price = value;
            }
        }

        public Product(string name, int quantity, decimal price)
        {
            _name = name;
            Quantity = quantity;
            Price = price;
        }

        public static Product operator +(Product p, int amount)
        {
            return new Product(p.Name, p.Quantity + amount, p.Price);
        }

        public static Product operator -(Product p, int amount)
        {
            return new Product(p.Name, p.Quantity - amount, p.Price);
        }

        public static bool operator ==(Product? a, Product? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Price == b.Price;
        }

        public static bool operator !=(Product? a, Product? b)
        {
            return !(a == b);
        }

        public static bool operator >(Product? a, Product? b)
        {
            if (a is null || b is null) return false;
            return a.Quantity > b.Quantity;
        }

        public static bool operator <(Product? a, Product? b)
        {
            if (a is null || b is null) return false;
            return a.Quantity < b.Quantity;
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Product other) return false;
            return Price == other.Price && Quantity == other.Quantity;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Price, Quantity);
        }

        public override string ToString()
        {
            return Name + " | Кількість: " + Quantity + " | Ціна: " + Price.ToString("0.##");
        }
    }
}