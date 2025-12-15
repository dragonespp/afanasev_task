// Задача 1
using System;

class TouristUser
{
    public string FullName { get; set; }
    public string PassportNumber { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }

    public TouristUser(string fullName, string passportNumber, string phone, string email)
    {
        FullName = fullName;
        PassportNumber = passportNumber;
        Phone = phone;
        Email = email;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"ФИО: {FullName}");
        Console.WriteLine($"Паспорт: {PassportNumber}");
        Console.WriteLine($"Телефон: {Phone}");
        Console.WriteLine($"Email: {Email}");
    }
}

class Program
{
    static void Main()
    {
        // Моделируем работу приложения
        TouristUser user = new TouristUser(
            "Иванов Иван Иванович",
            "1234 567890",
            "+7 900 123-45-67",
            "ivanov@mail.ru"
        );

        Console.WriteLine("Данные пользователя туристического агентства:");
        user.ShowInfo();

        Console.WriteLine("\nИзменим телефон...");
        user.Phone = "+7 900 111-22-33";

        Console.WriteLine("\nОбновлённые данные:");
        user.ShowInfo();

        Console.ReadKey();
    }
}

// Задача 2
using System;
using System.Collections.Generic;
using System.Linq;

class JewelryCustomer
{
    public string FullName { get; set; }
    public string Phone { get; set; }
    public string JewelryType { get; set; }
    public string Material { get; set; }
    public double Price { get; set; }
    public double Discount { get; set; } // %

    public JewelryCustomer(string fullName, string phone, string jewelryType,
                           string material, double price, double discount)
    {
        FullName = fullName;
        Phone = phone;
        JewelryType = jewelryType;
        Material = material;
        Price = price;
        Discount = discount;
    }

    public double FinalPrice()
    {
        return Price - (Price * Discount / 100);
    }

    public void ShowInfo()
    {
        Console.WriteLine($"ФИО: {FullName}");
        Console.WriteLine($"Телефон: {Phone}");
        Console.WriteLine($"Украшение: {JewelryType}");
        Console.WriteLine($"Материал: {Material}");
        Console.WriteLine($"Цена: {Price} руб.");
        Console.WriteLine($"Скидка: {Discount}%");
        Console.WriteLine($"Итого к оплате: {FinalPrice()} руб.");
        Console.WriteLine("----------------------------------");
    }
}

class Program
{
    static List<JewelryCustomer> customers = new List<JewelryCustomer>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ ЮВЕЛИРНОГО МАГАЗИНА ===");
            Console.WriteLine("1. Добавить покупателя");
            Console.WriteLine("2. Показать всех покупателей");
            Console.WriteLine("3. Поиск покупателя по телефону");
            Console.WriteLine("4. Общая прибыль магазина");
            Console.WriteLine("5. Выход");
            Console.Write("Выберите пункт: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    AddCustomerMenu();
                    break;

                case "2":
                    ShowAllCustomers();
                    break;

                case "3":
                    SearchCustomerMenu();
                    break;

                case "4":
                    Console.WriteLine($"Общая прибыль: {TotalProfit()} руб.");
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Ошибка: неверный пункт меню!");
                    break;
            }
        }
    }

    // --- МЕНЮ ДОБАВЛЕНИЯ ПОКУПАТЕЛЯ ---
    static void AddCustomerMenu()
    {
        Console.Write("Введите ФИО: ");
        string name = Console.ReadLine();

        Console.Write("Введите телефон: ");
        string phone = Console.ReadLine();

        Console.Write("Тип украшения (кольцо, браслет...): ");
        string jewelry = Console.ReadLine();

        Console.Write("Материал (золото, серебро...): ");
        string material = Console.ReadLine();

        Console.Write("Цена: ");
        double price = double.Parse(Console.ReadLine());

        Console.Write("Скидка (%): ");
        double discount = double.Parse(Console.ReadLine());

        customers.Add(new JewelryCustomer(name, phone, jewelry, material, price, discount));

        Console.WriteLine("Покупатель добавлен!");
    }

    // --- ВЫВОД ВСЕХ ---
    static void ShowAllCustomers()
    {
        if (customers.Count == 0)
        {
            Console.WriteLine("Список пуст.");
            return;
        }

        foreach (var c in customers)
            c.ShowInfo();
    }

    // --- ПОИСК ---
    static void SearchCustomerMenu()
    {
        Console.Write("Введите телефон для поиска: ");
        string phone = Console.ReadLine();

        var found = customers.FirstOrDefault(c => c.Phone == phone);

        if (found == null)
            Console.WriteLine("Покупатель не найден.");
        else
            found.ShowInfo();
    }

    // --- ПРИБЫЛЬ ---
    static double TotalProfit()
    {
        return customers.Sum(c => c.FinalPrice());
    }
}

// Задача 3
using System;
using System.Collections.Generic;
using System.Linq;

class SportCustomer
{
    public string FullName { get; set; }
    public int Age { get; set; }
    public string Product { get; set; }
    public string Size { get; set; }
    public double Price { get; set; }
    public string PaymentMethod { get; set; }

    public SportCustomer(string fullName, int age, string product,
                         string size, double price, string paymentMethod)
    {
        FullName = fullName;
        Age = age;
        Product = product;
        Size = size;
        Price = price;
        PaymentMethod = paymentMethod;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"ФИО: {FullName}");
        Console.WriteLine($"Возраст: {Age}");
        Console.WriteLine($"Товар: {Product}");
        Console.WriteLine($"Размер: {Size}");
        Console.WriteLine($"Цена: {Price} руб.");
        Console.WriteLine($"Оплата: {PaymentMethod}");
        Console.WriteLine("----------------------------------");
    }
}

class Program
{
    static List<SportCustomer> customers = new List<SportCustomer>();

    static void Main()
    {
        // --- ИЗНАЧАЛЬНОЕ ЗАПОЛНЕНИЕ СПИСКА ---
        InitCustomers();

        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ СПОРТИВНОГО МАГАЗИНА ===");
            Console.WriteLine("1. Добавить покупателя");
            Console.WriteLine("2. Поиск по возрасту");
            Console.WriteLine("3. Сортировка по стоимости");
            Console.WriteLine("4. Показать всех покупателей");
            Console.WriteLine("5. Выход");
            Console.Write("Выберите пункт: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    AddCustomerMenu();
                    break;

                case "2":
                    SearchByAgeMenu();
                    break;

                case "3":
                    SortByPrice();
                    break;

                case "4":
                    ShowAllCustomers();
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Ошибка: неверный пункт меню!");
                    break;
            }
        }
    }

    // --- НАЧАЛЬНЫЙ СПИСОК ПОКУПАТЕЛЕЙ ---
    static void InitCustomers()
    {
        customers.Add(new SportCustomer("Иванов Иван", 25, "Кроссовки", "42", 6500, "карта"));
        customers.Add(new SportCustomer("Петрова Анна", 19, "Футболка", "M", 1200, "наличные"));
        customers.Add(new SportCustomer("Сидоров Пётр", 32, "Шорты", "L", 1800, "карта"));
    }

    // --- Добавление покупателя ---
    static void AddCustomerMenu()
    {
        Console.Write("Введите ФИО: ");
        string name = Console.ReadLine();

        Console.Write("Возраст: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Выбранный товар: ");
        string product = Console.ReadLine();

        Console.Write("Размер: ");
        string size = Console.ReadLine();

        Console.Write("Цена: ");
        double price = double.Parse(Console.ReadLine());

        Console.Write("Способ оплаты (наличные/карта): ");
        string payment = Console.ReadLine();

        customers.Add(new SportCustomer(name, age, product, size, price, payment));

        Console.WriteLine("Покупатель добавлен!");
    }

    // --- Поиск по возрасту ---
    static void SearchByAgeMenu()
    {
        Console.Write("Введите возраст для поиска: ");
        int age = int.Parse(Console.ReadLine());

        var found = customers.Where(c => c.Age == age).ToList();

        if (found.Count == 0)
            Console.WriteLine("Покупатели не найдены.");
        else
            found.ForEach(c => c.ShowInfo());
    }

    // --- Сортировка по цене ---
    static void SortByPrice()
    {
        if (customers.Count == 0)
        {
            Console.WriteLine("Список пуст.");
            return;
        }

        var sorted = customers.OrderBy(c => c.Price).ToList();

        Console.WriteLine("Покупатели, отсортированные по цене:");
        foreach (var c in sorted)
            c.ShowInfo();
    }

    // --- Вывод всех покупателей ---
    static void ShowAllCustomers()
    {
        if (customers.Count == 0)
        {
            Console.WriteLine("Список пуст.");
            return;
        }

        foreach (var c in customers)
            c.ShowInfo();
    }
}

// Задача 4
using System;
using System.Collections.Generic;
using System.Linq;

class BuildingItem
{
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }
    public int MinStock { get; set; }

    public BuildingItem(string name, string category, double price, int quantity, int minStock)
    {
        Name = name;
        Category = category;
        Price = price;
        Quantity = quantity;
        MinStock = minStock;
    }

    // 1. Вывод информации о товаре
    public void ShowInfo()
    {
        Console.WriteLine($"Название: {Name}");
        Console.WriteLine($"Категория: {Category}");
        Console.WriteLine($"Цена: {Price} руб.");
        Console.WriteLine($"Количество на складе: {Quantity}");
        Console.WriteLine($"Минимальный остаток: {MinStock}");
        Console.WriteLine("----------------------------------");
    }

    // 2. Уменьшение количества после покупки
    public void Buy(int count)
    {
        if (count <= 0)
        {
            Console.WriteLine("Количество должно быть положительным.");
            return;
        }

        if (count > Quantity)
        {
            Console.WriteLine("Недостаточно товара на складе!");
            return;
        }

        Quantity -= count;
        Console.WriteLine($"Покупка выполнена! Остаток: {Quantity}");

        CheckStock();
    }

    // 3. Проверка остатков
    public void CheckStock()
    {
        if (Quantity < MinStock)
            Console.WriteLine($"⚠ Внимание! Остаток товара \"{Name}\" ниже минимального!");
    }
}
class Program
{
    static List<BuildingItem> items = new List<BuildingItem>();

    static void Main()
    {
        InitItems(); // начальные товары

        while (true)
        {
            Console.WriteLine("\n=== СТРОИТЕЛЬНЫЙ МАГАЗИН ===");
            Console.WriteLine("1. Добавить товар");
            Console.WriteLine("2. Удалить товар");
            Console.WriteLine("3. Просмотр всех товаров");
            Console.WriteLine("4. Поиск товара по названию");
            Console.WriteLine("5. Покупка товара");
            Console.WriteLine("6. Выход");
            Console.Write("Выберите пункт: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    AddItemMenu();
                    break;

                case "2":
                    DeleteItemMenu();
                    break;

                case "3":
                    ShowAllItems();
                    break;

                case "4":
                    SearchItemMenu();
                    break;

                case "5":
                    BuyItemMenu();
                    break;

                case "6":
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню!");
                    break;
            }
        }
    }

    // --- Начальные товары ---
    static void InitItems()
    {
        items.Add(new BuildingItem("Молоток", "Инструмент", 450, 20, 5));
        items.Add(new BuildingItem("Краска белая", "Отделка", 850, 15, 3));
    }

    // --- Добавление ---
    static void AddItemMenu()
    {
        Console.Write("Название: ");
        string name = Console.ReadLine();

        Console.Write("Категория: ");
        string category = Console.ReadLine();

        Console.Write("Цена: ");
        double price = double.Parse(Console.ReadLine());

        Console.Write("Количество: ");
        int qty = int.Parse(Console.ReadLine());

        Console.Write("Минимальный остаток: ");
        int min = int.Parse(Console.ReadLine());

        items.Add(new BuildingItem(name, category, price, qty, min));
        Console.WriteLine("Товар добавлен!");
    }

    // --- Удаление ---
    static void DeleteItemMenu()
    {
        Console.Write("Введите название товара для удаления: ");
        string name = Console.ReadLine();

        var item = items.FirstOrDefault(i => i.Name == name);

        if (item == null)
        {
            Console.WriteLine("Товар не найден.");
            return;
        }

        items.Remove(item);
        Console.WriteLine("Товар удалён.");
    }

    // --- Просмотр ---
    static void ShowAllItems()
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Список товаров пуст.");
            return;
        }

        foreach (var i in items)
            i.ShowInfo();
    }

    // --- Поиск ---
    static void SearchItemMenu()
    {
        Console.Write("Введите название: ");
        string name = Console.ReadLine();

        var item = items.FirstOrDefault(i => i.Name == name);

        if (item == null)
            Console.WriteLine("Товар не найден.");
        else
            item.ShowInfo();
    }

    // --- Покупка ---
    static void BuyItemMenu()
    {
        Console.Write("Введите название товара: ");
        string name = Console.ReadLine();

        var item = items.FirstOrDefault(i => i.Name == name);

        if (item == null)
        {
            Console.WriteLine("Товар не найден.");
            return;
        }

        Console.Write("Введите количество: ");
        int count = int.Parse(Console.ReadLine());

        item.Buy(count);
    }
}

// Задача 5

using System;
using System.Collections.Generic;

class ShelterAnimal
{
    public string Name { get; set; }
    public string Species { get; set; }
    public int Age { get; set; }
    public bool Vaccinated { get; set; }
    public DateTime ArrivalDate { get; set; }
    public string Status { get; set; } // "В приюте" или "Забрали домой"

    public ShelterAnimal(string name, string species, int age, bool vaccinated, DateTime arrivalDate, string status)
    {
        Name = name;
        Species = species;
        Age = age;
        Vaccinated = vaccinated;
        ArrivalDate = arrivalDate;
        Status = status;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Кличка: {Name}");
        Console.WriteLine($"Вид: {Species}");
        Console.WriteLine($"Возраст: {Age}");
        Console.WriteLine($"Прививки: {(Vaccinated ? "Да" : "Нет")}");
        Console.WriteLine($"Дата поступления: {ArrivalDate.ToShortDateString()}");
        Console.WriteLine($"Статус: {Status}");
        Console.WriteLine("------------------------------------");
    }
}

class Program
{
    static List<ShelterAnimal> animals = new List<ShelterAnimal>()
    {
        new ShelterAnimal("Борис", "Кот", 3, true, new DateTime(2024, 10, 1), "В приюте"),
        new ShelterAnimal("Рэкс", "Собака", 5, false, new DateTime(2024, 11, 12), "В приюте"),
    };

    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n=== Питомник для животных ===");
            Console.ResetColor();
            Console.WriteLine("1. Добавить новое животное");
            Console.WriteLine("2. Показать всех животных");
            Console.WriteLine("3. Показать животных без прививок");
            Console.WriteLine("4. Поиск по кличке");
            Console.WriteLine("5. Изменить статус «забрали домой»");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            choice = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();

            switch (choice)
            {
                case 1: AddAnimal(); break;
                case 2: ShowAllAnimals(); break;
                case 3: ShowUnvaccinatedAnimals(); break;
                case 4: SearchByName(); break;
                case 5: ChangeStatus(); break;
                case 0: break;
                default: Console.WriteLine("Неверный ввод."); break;
            }

        } while (choice != 0);
    }

    static void AddAnimal()
    {
        Console.Write("Введите кличку: ");
        string name = Console.ReadLine();

        Console.Write("Введите вид животного: ");
        string species = Console.ReadLine();

        Console.Write("Введите возраст: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Есть прививки? (да/нет): ");
        bool vaccinated = Console.ReadLine().ToLower() == "да";

        DateTime arrival = DateTime.Now;

        animals.Add(new ShelterAnimal(name, species, age, vaccinated, arrival, "В приюте"));

        Console.WriteLine("Животное добавлено!");
    }

    static void ShowAllAnimals()
    {
        Console.WriteLine("=== Все животные ===");

        foreach (var a in animals)
            a.PrintInfo();
    }

    static void ShowUnvaccinatedAnimals()
    {
        Console.WriteLine("=== Животные без прививок ===");

        foreach (var a in animals)
        {
            if (!a.Vaccinated)
                a.PrintInfo();
        }
    }

    static void SearchByName()
    {
        Console.Write("Введите кличку: ");
        string name = Console.ReadLine();

        foreach (var a in animals)
        {
            if (a.Name.ToLower() == name.ToLower())
            {
                Console.WriteLine("Найдено:");
                a.PrintInfo();
                return;
            }
        }

        Console.WriteLine("Животное не найдено.");
    }

    static void ChangeStatus()
    {
        Console.Write("Введите кличку животного: ");
        string name = Console.ReadLine();

        foreach (var a in animals)
        {
            if (a.Name.ToLower() == name.ToLower())
            {
                a.Status = "Забрали домой";
                Console.WriteLine("Статус изменён!");
                return;
            }
        }

        Console.WriteLine("Животное не найдено.");
    }
}

// Задача 6
using System;
using System.Collections.Generic;
using System.Linq;

class TaxiCar
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public double Mileage { get; set; }
    public string Status { get; set; } // "В работе" / "На ремонте"
    public string Driver { get; set; }

    public TaxiCar(string brand, string model, int year, double mileage, string status, string driver)
    {
        Brand = brand;
        Model = model;
        Year = year;
        Mileage = mileage;
        Status = status;
        Driver = driver;
    }

    // Вывод информации об автомобиле
    public void ShowInfo()
    {
        Console.WriteLine($"Марка: {Brand}");
        Console.WriteLine($"Модель: {Model}");
        Console.WriteLine($"Год выпуска: {Year}");
        Console.WriteLine($"Пробег: {Mileage} км");
        Console.WriteLine($"Состояние: {Status}");
        Console.WriteLine($"Водитель: {Driver}");
        Console.WriteLine("----------------------------------");
    }

    // Установка состояния
    public void SetStatus(string newStatus)
    {
        Status = newStatus;
        Console.WriteLine($"Состояние обновлено: {Status}");
    }

    // Обновление пробега
    public void UpdateMileage(double additionalMileage)
    {
        if (additionalMileage < 0)
        {
            Console.WriteLine("Невозможно уменьшить пробег!");
            return;
        }
        Mileage += additionalMileage;
        Console.WriteLine($"Пробег обновлён: {Mileage} км");
    }
}

class Program
{
    static List<TaxiCar> cars = new List<TaxiCar>();

    static void Main()
    {
        InitCars(); // Изначально заполняем список

        int choice;
        do
        {
            Console.WriteLine("\n=== Таксопарк ===");
            Console.ResetColor();
            Console.WriteLine("1. Добавить автомобиль");
            Console.WriteLine("2. Показать все автомобили");
            Console.WriteLine("3. Поиск по водителю");
            Console.WriteLine("4. Обновить пробег");
            Console.WriteLine("5. Изменить состояние автомобиля");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            choice = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();

            switch (choice)
            {
                case 1: AddCar(); break;
                case 2: ShowAllCars(); break;
                case 3: SearchByDriver(); break;
                case 4: UpdateCarMileage(); break;
                case 5: ChangeCarStatus(); break;
                case 0: break;
                default: Console.WriteLine("Неверный пункт меню!"); break;
            }

        } while (choice != 0);
    }

    // ---------------- Инициализация ----------------
    static void InitCars()
    {
        cars.Add(new TaxiCar("Toyota", "Camry", 2018, 85000, "В работе", "Иванов И."));
        cars.Add(new TaxiCar("Hyundai", "Solaris", 2020, 45000, "В работе", "Петров С."));
    }

    // ---------------- Меню ----------------
    static void AddCar()
    {
        Console.Write("Марка: ");
        string brand = Console.ReadLine();

        Console.Write("Модель: ");
        string model = Console.ReadLine();

        Console.Write("Год выпуска: ");
        int year = Convert.ToInt32(Console.ReadLine());

        Console.Write("Пробег: ");
        double mileage = Convert.ToDouble(Console.ReadLine());

        Console.Write("Состояние (В работе / На ремонте): ");
        string status = Console.ReadLine();

        Console.Write("Водитель: ");
        string driver = Console.ReadLine();

        cars.Add(new TaxiCar(brand, model, year, mileage, status, driver));
        Console.WriteLine("Автомобиль добавлен!");
    }

    static void ShowAllCars()
    {
        if (cars.Count == 0)
        {
            Console.WriteLine("Список автомобилей пуст.");
            return;
        }

        foreach (var car in cars)
            car.ShowInfo();
    }

    static void SearchByDriver()
    {
        Console.Write("Введите имя водителя: ");
        string driver = Console.ReadLine();

        var car = cars.FirstOrDefault(c => c.Driver.ToLower() == driver.ToLower());

        if (car == null)
            Console.WriteLine("Автомобиль с таким водителем не найден.");
        else
            car.ShowInfo();
    }

    static void UpdateCarMileage()
    {
        Console.Write("Введите имя водителя автомобиля: ");
        string driver = Console.ReadLine();

        var car = cars.FirstOrDefault(c => c.Driver.ToLower() == driver.ToLower());

        if (car == null)
        {
            Console.WriteLine("Автомобиль не найден.");
            return;
        }

        Console.Write("Введите добавочный пробег: ");
        double km = Convert.ToDouble(Console.ReadLine());
        car.UpdateMileage(km);
    }

    static void ChangeCarStatus()
    {
        Console.Write("Введите имя водителя автомобиля: ");
        string driver = Console.ReadLine();

        var car = cars.FirstOrDefault(c => c.Driver.ToLower() == driver.ToLower());

        if (car == null)
        {
            Console.WriteLine("Автомобиль не найден.");
            return;
        }

        Console.Write("Введите новое состояние (В работе / На ремонте): ");
        string status = Console.ReadLine();
        car.SetStatus(status);
    }
}


