using System;
using System.Collections.Generic;
using System.Linq;

enum Currency { RUB, USD, EUR }

enum PlayerRank { Novice, Adept, Expert, Master }

enum ReservationStatus { Pending, Confirmed, Cancelled, Completed }

enum PrivacyLevel { Public, FriendsOnly, Private }

class CalendarEvent
{
    public string EventName { get; }
    public DateTime EventDate { get; }
    public int DurationMinutes { get; }

    public CalendarEvent(string name, DateTime date, int duration)
    {
        EventName = name;
        EventDate = date;
        DurationMinutes = duration;
    }

    public bool IsToday => EventDate.Date == DateTime.Today;
    public TimeSpan? TimeUntilEvent => EventDate > DateTime.Now ? EventDate - DateTime.Now : (TimeSpan?)null;
}

class Money
{
    public decimal Amount { get; }
    public Currency Currency { get; }

    public Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public Money ConvertTo(Currency targetCurrency, decimal exchangeRate)
    {
        if (Currency == targetCurrency) return new Money(Amount, targetCurrency);
        decimal converted = Amount * exchangeRate;
        return new Money(converted, targetCurrency);
    }
}

class Wallet
{
    private List<Money> _moneys = new List<Money>();

    public void AddMoney(Money money) => _moneys.Add(money);

    public decimal TotalInRub
    {
        get
        {
            decimal total = 0;
            foreach (var m in _moneys)
            {
                if (m.Currency == Currency.RUB) total += m.Amount;
                else if (m.Currency == Currency.USD) total += m.Amount * 90;
                else if (m.Currency == Currency.EUR) total += m.Amount * 100;
            }
            return total;
        }
    }
}

class AppSettings
{
    private string _theme;
    private int _fontSize;
    private bool _isNotificationsEnabled;

    public string Theme
    {
        get => _theme;
        set
        {
            if (value == "Light" || value == "Dark" || value == "System")
                _theme = value;
            else
                throw new ArgumentException("Theme must be Light, Dark or System");
        }
    }

    public int FontSize
    {
        get => _fontSize;
        set
        {
            if (value < 8 || value > 72)
                throw new ArgumentException("Font size must be between 8 and 72");
            _fontSize = value;
        }
    }

    public bool IsNotificationsEnabled
    {
        get => _isNotificationsEnabled;
        set => _isNotificationsEnabled = value;
    }

    public AppSettings()
    {
        Theme = "Light";
        FontSize = 12;
        IsNotificationsEnabled = true;
    }

    public AppSettings(string theme, int fontSize, bool notifications)
    {
        Theme = theme;
        FontSize = fontSize;
        IsNotificationsEnabled = notifications;
    }

    public void ResetToDefault()
    {
        Theme = "Light";
        FontSize = 12;
        IsNotificationsEnabled = true;
    }
}

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}

class TechProduct : Product
{
    public int WarrantyMonths { get; set; }
}

class Cart
{
    private List<Product> _products = new List<Product>();

    public decimal TotalPrice => _products.Sum(p => p.Price);

    public void Add(Product product) => _products.Add(product);
    public void Add(Product product, int quantity)
    {
        for (int i = 0; i < quantity; i++)
            _products.Add(product);
    }
    public void Add(TechProduct product)
    {
        _products.Add(product);
        Console.WriteLine($"Добавлен TechProduct: {product.Name}, гарантия {product.WarrantyMonths} мес.");
    }
}

class Player
{
    public string Name { get; }
    public int Experience { get; private set; }

    public PlayerRank Rank
    {
        get
        {
            if (Experience < 1000) return PlayerRank.Novice;
            if (Experience < 5000) return PlayerRank.Adept;
            if (Experience < 10000) return PlayerRank.Expert;
            return PlayerRank.Master;
        }
    }

    public Player(string name, int exp)
    {
        Name = name;
        Experience = exp;
    }

    public void GainExperience(int amount)
    {
        Experience += amount;
    }
}

class Movie
{
    public string Title { get; }
    public string Genre { get; }
    public int DurationMinutes { get; }
    public double Rating { get; }

    public Movie(string title, string genre, int duration, double rating)
    {
        Title = title;
        Genre = genre;
        DurationMinutes = duration;
        Rating = rating;
    }
}

class MovieLibrary
{
    private static List<Movie> _allMovies = new List<Movie>();
    public static int TotalMoviesCount => _allMovies.Count;

    public void AddMovie(Movie m) => _allMovies.Add(m);
    public List<Movie> GetMoviesByGenre(string genre) => _allMovies.Where(m => m.Genre == genre).ToList();
    public static List<Movie> GetGlobalTopRated(int count) => _allMovies.OrderByDescending(m => m.Rating).Take(count).ToList();
}

class Temperature
{
    private double _celsius;

    public double Celsius
    {
        get => _celsius;
        set => _celsius = value;
    }

    public double Fahrenheit
    {
        get => _celsius * 9 / 5 + 32;
        set => _celsius = (value - 32) * 5 / 9;
    }

    public double Kelvin
    {
        get => _celsius + 273.15;
        set => _celsius = value - 273.15;
    }

    public Temperature() : this(0) { }
    public Temperature(double celsius) => _celsius = celsius;
    public Temperature(string str)
    {
        var parts = str.Split(' ');
        double val = double.Parse(parts[0]);
        string unit = parts[1];

        if (unit == "C") _celsius = val;
        else if (unit == "F") Fahrenheit = val;
        else throw new ArgumentException("Unknown unit");
    }

    public override string ToString() => $"{Celsius:F1}°C ({Fahrenheit:F1}°F, {Kelvin:F1}K)";
}

class Reservation
{
    public int Id { get; }
    public string CustomerName { get; }
    public int TableNumber { get; }
    public DateTime DateTime { get; }

    private ReservationStatus _status;
    public ReservationStatus Status
    {
        get => _status;
        private set => _status = value;
    }

    public Reservation(int id, string name, int table, DateTime dateTime)
    {
        Id = id;
        CustomerName = name;
        TableNumber = table;
        DateTime = dateTime;
        _status = ReservationStatus.Pending;
    }

    public void Confirm()
    {
        if (_status == ReservationStatus.Pending)
            _status = ReservationStatus.Confirmed;
        else
            throw new InvalidOperationException($"Cannot confirm from {_status}");
    }

    public void Cancel()
    {
        if (_status == ReservationStatus.Pending || _status == ReservationStatus.Confirmed)
            _status = ReservationStatus.Cancelled;
        else
            throw new InvalidOperationException($"Cannot cancel from {_status}");
    }

    public void MarkAsCompleted()
    {
        if (_status == ReservationStatus.Confirmed)
            _status = ReservationStatus.Completed;
        else
            throw new InvalidOperationException($"Cannot complete from {_status}");
    }
}

abstract class Shape
{
    public abstract double Area { get; }
    public abstract double Perimeter { get; }
    public virtual void PrintInfo() => Console.WriteLine($"Area: {Area:F2}, Perimeter: {Perimeter:F2}");
}

class Circle : Shape
{
    public double Radius { get; }
    public Circle(double r) => Radius = r;
    public override double Area => Math.PI * Radius * Radius;
    public override double Perimeter => 2 * Math.PI * Radius;
}

class Rectangle : Shape
{
    public double Width { get; }
    public double Height { get; }
    public Rectangle(double w, double h) => (Width, Height) = (w, h);
    public override double Area => Width * Height;
    public override double Perimeter => 2 * (Width + Height);
}

class Triangle : Shape
{
    public double A { get; }
    public double B { get; }
    public double C { get; }
    public Triangle(double a, double b, double c) => (A, B, C) = (a, b, c);
    public override double Area
    {
        get
        {
            double s = (A + B + C) / 2;
            return Math.Sqrt(s * (s - A) * (s - B) * (s - C));
        }
    }
    public override double Perimeter => A + B + C;
}

class ShapeCollection
{
    private List<Shape> _shapes = new List<Shape>();
    public void AddShape(Shape s) => _shapes.Add(s);
    public void PrintAllAreas() => _shapes.ForEach(s => Console.WriteLine($"Area: {s.Area:F2}"));
    public double GetTotalPerimeter() => _shapes.Sum(s => s.Perimeter);
}

class UserProfile
{
    public string Username { get; }
    public DateTime BirthDate { get; }
    public int FriendsCount { get; private set; }
    public int PostsCount { get; private set; }
    public PrivacyLevel Privacy { get; set; }

    public int Age => DateTime.Today.Year - BirthDate.Year - (DateTime.Today.DayOfYear < BirthDate.DayOfYear ? 1 : 0);

    public UserProfile(string username, DateTime birth, int friends, int posts, PrivacyLevel privacy)
    {
        Username = username;
        BirthDate = birth;
        FriendsCount = friends;
        PostsCount = posts;
        Privacy = privacy;
    }

    public UserProfile(string username, DateTime birth) : this(username, birth, 0, 0, PrivacyLevel.Public) { }

    public void AddFriend() => FriendsCount++;
    public void AddPost() => PostsCount++;

    public string GetPublicInfo()
    {
        return Privacy switch
        {
            PrivacyLevel.Public => $"{Username}, {Age} лет, друзей: {FriendsCount}, постов: {PostsCount}",
            PrivacyLevel.FriendsOnly => $"{Username}, {Age} лет",
            PrivacyLevel.Private => Username,
            _ => Username
        };
    }
}

class SocialNetwork
{
    private List<UserProfile> _users = new List<UserProfile>();

    public void AddUser(UserProfile u) => _users.Add(u);

    public UserProfile FindMostActiveUser()
    {
        return _users.OrderByDescending(u => (double)u.PostsCount / (u.FriendsCount == 0 ? 1 : u.FriendsCount)).FirstOrDefault();
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задача 11: Календарь ===");
        var past = new CalendarEvent("Вчера", DateTime.Now.AddDays(-1), 30);
        var today = new CalendarEvent("Сегодня", DateTime.Now, 60);
        var future = new CalendarEvent("Завтра", DateTime.Now.AddDays(1), 45);
        Console.WriteLine($"{past.EventName}: IsToday={past.IsToday}, Осталось={past.TimeUntilEvent}");
        Console.WriteLine($"{today.EventName}: IsToday={today.IsToday}, Осталось={today.TimeUntilEvent}");
        Console.WriteLine($"{future.EventName}: IsToday={future.IsToday}, Осталось={future.TimeUntilEvent}");

        Console.WriteLine("\n=== Задача 12: Кошелек ===");
        var wallet = new Wallet();
        wallet.AddMoney(new Money(100, Currency.RUB));
        wallet.AddMoney(new Money(50, Currency.USD));
        wallet.AddMoney(new Money(20, Currency.EUR));
        Console.WriteLine($"Всего в рублях: {wallet.TotalInRub}");

        Console.WriteLine("\n=== Задача 13: Настройки ===");
        try
        {
            var settings = new AppSettings("Dark", 10, false);
            Console.WriteLine($"Theme={settings.Theme}, Font={settings.FontSize}");
            settings.Theme = "Invalid";
        }
        catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }

        Console.WriteLine("\n=== Задача 14: Магазин техники ===");
        var cart = new Cart();
        var prod = new Product { Id = 1, Name = "Мышь", Price = 500 };
        var tech = new TechProduct { Id = 2, Name = "Ноутбук", Price = 50000, WarrantyMonths = 12 };
        cart.Add(prod);
        cart.Add(prod, 2);
        cart.Add(tech);
        Console.WriteLine($"Общая цена: {cart.TotalPrice}");

        Console.WriteLine("\n=== Задача 15: Уровни игрока ===");
        var player = new Player("Алекс", 950);
        Console.WriteLine($"{player.Name}, опыт {player.Experience}, ранг {player.Rank}");
        player.GainExperience(100);
        Console.WriteLine($"{player.Name}, опыт {player.Experience}, ранг {player.Rank}");

        Console.WriteLine("\n=== Задача 16: Библиотека фильмов ===");
        var lib1 = new MovieLibrary();
        var lib2 = new MovieLibrary();
        lib1.AddMovie(new Movie("Интерстеллар", "Sci-Fi", 169, 8.6));
        lib1.AddMovie(new Movie("Начало", "Sci-Fi", 148, 8.8));
        lib2.AddMovie(new Movie("Титаник", "Drama", 194, 7.9));
        Console.WriteLine($"Всего фильмов: {MovieLibrary.TotalMoviesCount}");
        var top = MovieLibrary.GetGlobalTopRated(2);
        Console.WriteLine("Топ-2: " + string.Join(", ", top.Select(m => m.Title)));

        Console.WriteLine("\n=== Задача 17: Температура ===");
        var t1 = new Temperature();
        var t2 = new Temperature(25);
        var t3 = new Temperature("77.0 F");
        Console.WriteLine(t1);
        Console.WriteLine(t2);
        Console.WriteLine(t3);
        t3.Celsius = 0;
        Console.WriteLine($"После изменения: {t3}");

        Console.WriteLine("\n=== Задача 18: Бронирование ===");
        var res = new Reservation(1, "Иван", 5, DateTime.Now.AddDays(1));
        res.Confirm();
        try { res.Cancel(); Console.WriteLine("Отменено"); }
        catch (Exception e) { Console.WriteLine($"Ошибка: {e.Message}"); }

        Console.WriteLine("\n=== Задача 19: Фигуры ===");
        var shapes = new ShapeCollection();
        shapes.AddShape(new Circle(5));
        shapes.AddShape(new Rectangle(4, 6));
        shapes.AddShape(new Triangle(3, 4, 5));
        shapes.PrintAllAreas();
        Console.WriteLine($"Суммарный периметр: {shapes.GetTotalPerimeter():F2}");

        Console.WriteLine("\n=== Задача 20: Соцсеть ===");
        var net = new SocialNetwork();
        var u1 = new UserProfile("Петр", new DateTime(1990, 5, 10), 150, 300, PrivacyLevel.Public);
        var u2 = new UserProfile("Мария", new DateTime(1995, 8, 20), 50, 10, PrivacyLevel.FriendsOnly);
        net.AddUser(u1);
        net.AddUser(u2);
        Console.WriteLine(u1.GetPublicInfo());
        Console.WriteLine(u2.GetPublicInfo());
        var active = net.FindMostActiveUser();
        Console.WriteLine($"Самый активный: {active?.Username}");
    }
}