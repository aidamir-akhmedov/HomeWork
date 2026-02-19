using System;
using System.Collections.Generic;

public class CalendarEvent
{
    public string EventName { get; set; }
    public DateTime EventDate { get; set; }
    public int DurationMinutes { get; set; }

    public CalendarEvent(string eventName, DateTime eventDate, int durationMinutes)
    {
        EventName = eventName;
        EventDate = eventDate;
        DurationMinutes = durationMinutes;
    }

    public bool IsToday => EventDate.Date == DateTime.Today;

    public TimeSpan? TimeUntilEvent
    {
        get
        {
            if (EventDate < DateTime.Now)
                return null;

            return EventDate - DateTime.Now;
        }
    }
}

public enum Currency
{
    RUB,
    USD,
    EUR
}

public class Money
{
    public decimal Amount { get; set; }
    public Currency Currency { get; set; }

    public Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public Money ConvertTo(Currency targetCurrency, decimal exchangeRate)
    {
        return new Money(Amount * exchangeRate, targetCurrency);
    }
}

public class Wallet
{
    private List<Money> moneys = new List<Money>();

    public void AddMoney(Money money)
    {
        moneys.Add(money);
    }

    public decimal TotalInRub
    {
        get
        {
            decimal total = 0;
            foreach (var money in moneys)
            {
                switch (money.Currency)
                {
                    case Currency.RUB:
                        total += money.Amount;
                        break;
                    case Currency.USD:
                        total += money.Amount * 90;
                        break;
                    case Currency.EUR:
                        total += money.Amount * 100;
                        break;
                }
            }
            return total;
        }
    }
}

public class AppSettings
{
    private string theme;
    private int fontSize;
    private bool isNotificationsEnabled;

    public string Theme
    {
        get { return theme; }
        set
        {
            if (value == "Light" || value == "Dark" || value == "System")
                theme = value;
            else
                theme = "System";
        }
    }

    public int FontSize
    {
        get { return fontSize; }
        set
        {
            if (value >= 8 && value <= 72)
                fontSize = value;
            else
                fontSize = 14;
        }
    }

    public bool IsNotificationsEnabled
    {
        get { return isNotificationsEnabled; }
        set { isNotificationsEnabled = value; }
    }

    public AppSettings()
    {
        Theme = "System";
        FontSize = 14;
        IsNotificationsEnabled = true;
    }

    public AppSettings(string theme, int fontSize, bool isNotificationsEnabled)
    {
        Theme = theme;
        FontSize = fontSize;
        IsNotificationsEnabled = isNotificationsEnabled;
    }

    public void ResetToDefault()
    {
        Theme = "System";
        FontSize = 14;
        IsNotificationsEnabled = true;
    }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }

    public Product(int id, string name, decimal price)
    {
        Id = id;
        Name = name;
        Price = price;
    }
}

public class TechProduct : Product
{
    public int WarrantyMonths { get; set; }

    public TechProduct(int id, string name, decimal price, int warrantyMonths) : base(id, name, price)
    {
        WarrantyMonths = warrantyMonths;
    }
}

public class Cart
{
    private List<Product> products = new List<Product>();

    public void Add(Product product)
    {
        products.Add(product);
    }

    public void Add(Product product, int quantity)
    {
        for (int i = 0; i < quantity; i++)
        {
            products.Add(new Product(product.Id, product.Name, product.Price));
        }
    }

    public void Add(TechProduct product)
    {
        products.Add(product);
        Console.WriteLine($"Добавлен тех. продукт с гарантией {product.WarrantyMonths} мес.");
    }

    public decimal TotalPrice
    {
        get
        {
            decimal total = 0;
            foreach (var product in products)
                total += product.Price;
            return total;
        }
    }
}

public enum PlayerRank
{
    Novice,
    Adept,
    Expert,
    Master
}

public class Player
{
    public string Name { get; set; }
    public int Experience { get; private set; }

    public PlayerRank Rank
    {
        get
        {
            if (Experience < 1000)
                return PlayerRank.Novice;
            else if (Experience < 5000)
                return PlayerRank.Adept;
            else if (Experience < 10000)
                return PlayerRank.Expert;
            else
                return PlayerRank.Master;
        }
    }

    public Player(string name, int experience)
    {
        Name = name;
        Experience = experience;
    }

    public void GainExperience(int amount)
    {
        Experience += amount;
    }
}

public class Movie
{
    public string Title { get; set; }
    public string Genre { get; set; }
    public int DurationMinutes { get; set; }
    public double Rating { get; set; }

    public Movie(string title, string genre, int durationMinutes, double rating)
    {
        Title = title;
        Genre = genre;
        DurationMinutes = durationMinutes;
        Rating = rating;
    }
}

public class MovieLibrary
{
    private static List<Movie> allMovies = new List<Movie>();
    public static int TotalMoviesCount => allMovies.Count;

    private List<Movie> libraryMovies = new List<Movie>();

    public void AddMovie(Movie movie)
    {
        libraryMovies.Add(movie);
        allMovies.Add(movie);
    }

    public List<Movie> GetMoviesByGenre(string genre)
    {
        List<Movie> result = new List<Movie>();
        foreach (var movie in libraryMovies)
        {
            if (movie.Genre == genre)
                result.Add(movie);
        }
        return result;
    }

    public static List<Movie> GetGlobalTopRated(int count)
    {
        List<Movie> sorted = new List<Movie>(allMovies);
        for (int i = 0; i < sorted.Count - 1; i++)
        {
            for (int j = i + 1; j < sorted.Count; j++)
            {
                if (sorted[j].Rating > sorted[i].Rating)
                {
                    var temp = sorted[i];
                    sorted[i] = sorted[j];
                    sorted[j] = temp;
                }
            }
        }

        List<Movie> result = new List<Movie>();
        for (int i = 0; i < Math.Min(count, sorted.Count); i++)
            result.Add(sorted[i]);

        return result;
    }
}

public class Temperature
{
    private double celsius;

    public double Celsius
    {
        get { return celsius; }
        set { celsius = value; }
    }

    public double Fahrenheit
    {
        get { return celsius * 9 / 5 + 32; }
        set { celsius = (value - 32) * 5 / 9; }
    }

    public double Kelvin
    {
        get { return celsius + 273.15; }
        set { celsius = value - 273.15; }
    }

    public Temperature()
    {
        celsius = 0;
    }

    public Temperature(double celsius)
    {
        this.celsius = celsius;
    }

    public Temperature(string tempString)
    {
        string[] parts = tempString.Split(' ');
        double value = double.Parse(parts[0]);
        string unit = parts[1];

        if (unit == "C")
            celsius = value;
        else if (unit == "F")
            Fahrenheit = value;
    }

    public override string ToString()
    {
        return $"{celsius:F1}°C ({Fahrenheit:F1}°F, {Kelvin:F1}K)";
    }
}

public enum ReservationStatus
{
    Pending,
    Confirmed,
    Cancelled,
    Completed
}

public class Reservation
{
    public int Id { get; set; }
    public string CustomerName { get; set; }
    public int TableNumber { get; set; }
    public DateTime DateTime { get; set; }

    private ReservationStatus status;

    public ReservationStatus Status
    {
        get { return status; }
        private set { status = value; }
    }

    public Reservation(int id, string customerName, int tableNumber, DateTime dateTime)
    {
        Id = id;
        CustomerName = customerName;
        TableNumber = tableNumber;
        DateTime = dateTime;
        Status = ReservationStatus.Pending;
    }

    public void Confirm()
    {
        if (Status == ReservationStatus.Pending)
            Status = ReservationStatus.Confirmed;
        else
            Console.WriteLine($"Невозможно подтвердить бронь со статусом {Status}");
    }

    public void Cancel()
    {
        if (Status == ReservationStatus.Pending || Status == ReservationStatus.Confirmed)
            Status = ReservationStatus.Cancelled;
        else
            Console.WriteLine($"Невозможно отменить бронь со статусом {Status}");
    }

    public void MarkAsCompleted()
    {
        if (Status == ReservationStatus.Confirmed)
            Status = ReservationStatus.Completed;
        else
            Console.WriteLine($"Невозможно завершить бронь со статусом {Status}");
    }
}

public abstract class Shape
{
    public abstract double Area { get; }
    public abstract double Perimeter { get; }

    public virtual void PrintInfo()
    {
        Console.WriteLine($"Площадь: {Area:F2}, Периметр: {Perimeter:F2}");
    }
}

public class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double Area => Math.PI * Radius * Radius;
    public override double Perimeter => 2 * Math.PI * Radius;
}

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override double Area => Width * Height;
    public override double Perimeter => 2 * (Width + Height);
}

public class Triangle : Shape
{
    public double SideA { get; set; }
    public double SideB { get; set; }
    public double SideC { get; set; }

    public Triangle(double sideA, double sideB, double sideC)
    {
        SideA = sideA;
        SideB = sideB;
        SideC = sideC;
    }

    public override double Perimeter => SideA + SideB + SideC;

    public override double Area
    {
        get
        {
            double p = Perimeter / 2;
            return Math.Sqrt(p * (p - SideA) * (p - SideB) * (p - SideC));
        }
    }
}

public class ShapeCollection
{
    private List<Shape> shapes = new List<Shape>();

    public void AddShape(Shape shape)
    {
        shapes.Add(shape);
    }

    public void PrintAllAreas()
    {
        foreach (var shape in shapes)
        {
            Console.WriteLine($"Площадь: {shape.Area:F2}");
        }
    }

    public double GetTotalPerimeter()
    {
        double total = 0;
        foreach (var shape in shapes)
            total += shape.Perimeter;
        return total;
    }
}

public enum PrivacyLevel
{
    Public,
    FriendsOnly,
    Private
}

public class UserProfile
{
    public string Username { get; set; }
    public DateTime BirthDate { get; set; }
    public int FriendsCount { get; private set; }
    public int PostsCount { get; private set; }
    public PrivacyLevel Privacy { get; set; }

    public int Age
    {
        get
        {
            int age = DateTime.Now.Year - BirthDate.Year;
            if (DateTime.Now < BirthDate.AddYears(age))
                age--;
            return age;
        }
    }

    public UserProfile(string username, DateTime birthDate)
    {
        Username = username;
        BirthDate = birthDate;
        FriendsCount = 0;
        PostsCount = 0;
        Privacy = PrivacyLevel.Public;
    }

    public UserProfile(string username, DateTime birthDate, int friendsCount, int postsCount, PrivacyLevel privacy)
    {
        Username = username;
        BirthDate = birthDate;
        FriendsCount = friendsCount;
        PostsCount = postsCount;
        Privacy = privacy;
    }

    public void AddFriend()
    {
        FriendsCount++;
    }

    public void AddPost()
    {
        PostsCount++;
    }

    public string GetPublicInfo()
    {
        switch (Privacy)
        {
            case PrivacyLevel.Public:
                return $"{Username}, возраст: {Age}, друзей: {FriendsCount}, постов: {PostsCount}";
            case PrivacyLevel.FriendsOnly:
                return $"{Username}, возраст: {Age}";
            case PrivacyLevel.Private:
                return Username;
            default:
                return Username;
        }
    }
}

public class SocialNetwork
{
    private List<UserProfile> users = new List<UserProfile>();

    public void AddUser(UserProfile user)
    {
        users.Add(user);
    }

    public UserProfile FindMostActiveUser()
    {
        if (users.Count == 0) return null;

        UserProfile mostActive = users[0];
        double maxRatio = 0;

        foreach (var user in users)
        {
            if (user.FriendsCount > 0)
            {
                double ratio = (double)user.PostsCount / user.FriendsCount;
                if (ratio > maxRatio)
                {
                    maxRatio = ratio;
                    mostActive = user;
                }
            }
        }

        return mostActive;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 11 Календарь");
        var pastEvent = new CalendarEvent("Встреча", DateTime.Now.AddDays(-5), 60);
        var todayEvent = new CalendarEvent("Обед", DateTime.Today.AddHours(14), 30);
        var futureEvent = new CalendarEvent("Концерт", DateTime.Now.AddDays(10), 120);

        Console.WriteLine($"{pastEvent.EventName}: Сегодня? {pastEvent.IsToday}, Осталось: {pastEvent.TimeUntilEvent?.ToString() ?? "прошло"}");
        Console.WriteLine($"{todayEvent.EventName}: Сегодня? {todayEvent.IsToday}, Осталось: {todayEvent.TimeUntilEvent?.ToString() ?? "прошло"}");
        Console.WriteLine($"{futureEvent.EventName}: Сегодня? {futureEvent.IsToday}, Осталось: {futureEvent.TimeUntilEvent?.ToString() ?? "прошло"}");

        Console.WriteLine("\nЗадача 12");
        var wallet = new Wallet();
        wallet.AddMoney(new Money(1000, Currency.RUB));
        wallet.AddMoney(new Money(50, Currency.USD));
        wallet.AddMoney(new Money(30, Currency.EUR));

        Console.WriteLine($"Всего в рублях: {wallet.TotalInRub}");

        Console.WriteLine("\nЗадача 13");
        var settings = new AppSettings("Dark", 16, false);
        Console.WriteLine($"Тема: {settings.Theme}, Размер шрифта: {settings.FontSize}, Уведомления: {settings.IsNotificationsEnabled}");

        settings.Theme = "Invalid";
        settings.FontSize = 100;
        Console.WriteLine($"После невалидных значений: Тема: {settings.Theme}, Размер: {settings.FontSize}");

        settings.ResetToDefault();
        Console.WriteLine($"После сброса: Тема: {settings.Theme}, Размер: {settings.FontSize}");

        Console.WriteLine("\nЗадача 14");
        var cart = new Cart();
        var product1 = new Product(1, "Книга", 500);
        var product2 = new TechProduct(2, "Ноутбук", 50000, 24);

        cart.Add(product1);
        cart.Add(product1, 3);
        cart.Add(product2);

        Console.WriteLine($"Общая стоимость корзины: {cart.TotalPrice}");

        Console.WriteLine("\nЗадача 15");
        var player = new Player("Игрок1", 500);
        Console.WriteLine($"Опыт: {player.Experience}, Ранг: {player.Rank}");

        player.GainExperience(600);
        Console.WriteLine($"Опыт: {player.Experience}, Ранг: {player.Rank}");

        player.GainExperience(4000);
        Console.WriteLine($"Опыт: {player.Experience}, Ранг: {player.Rank}");

        player.GainExperience(5000);
        Console.WriteLine($"Опыт: {player.Experience}, Ранг: {player.Rank}");

        Console.WriteLine("\nЗадача 16");
        var lib1 = new MovieLibrary();
        var lib2 = new MovieLibrary();

        lib1.AddMovie(new Movie("Inception", "Sci-Fi", 148, 8.8));
        lib1.AddMovie(new Movie("Titanic", "Drama", 194, 7.9));
        lib2.AddMovie(new Movie("The Matrix", "Sci-Fi", 136, 8.7));
        lib2.AddMovie(new Movie("Avatar", "Sci-Fi", 162, 7.8));

        Console.WriteLine($"Всего фильмов: {MovieLibrary.TotalMoviesCount}");
        Console.WriteLine("Топ фильмы:");
        foreach (var movie in MovieLibrary.GetGlobalTopRated(2))
        {
            Console.WriteLine($"- {movie.Title} ({movie.Rating})");
        }

        Console.WriteLine("\nЗадача 17");
        var temp1 = new Temperature();
        var temp2 = new Temperature(25);
        var temp3 = new Temperature("77 F");

        Console.WriteLine(temp1);
        Console.WriteLine(temp2);
        Console.WriteLine(temp3);

        temp3.Celsius = 30;
        Console.WriteLine($"После изменения: {temp3}");

        Console.WriteLine("\nЗадача 18");
        var reservation = new Reservation(1, "Иван", 5, DateTime.Now.AddHours(2));
        Console.WriteLine($"Статус: {reservation.Status}");

        reservation.Confirm();
        Console.WriteLine($"Статус: {reservation.Status}");

        reservation.MarkAsCompleted();
        Console.WriteLine($"Статус: {reservation.Status}");

        reservation.Cancel();

        Console.WriteLine("\nЗадача 19");
        var collection = new ShapeCollection();
        collection.AddShape(new Circle(5));
        collection.AddShape(new Rectangle(4, 6));
        collection.AddShape(new Triangle(3, 4, 5));

        collection.PrintAllAreas();
        Console.WriteLine($"Общий периметр: {collection.GetTotalPerimeter():F2}");

        Console.WriteLine("\nЗадача 20");
        var network = new SocialNetwork();

        var user1 = new UserProfile("Анна", new DateTime(1995, 5, 15), 150, 300, PrivacyLevel.Public);
        var user2 = new UserProfile("Борис", new DateTime(1990, 3, 10), 80, 200, PrivacyLevel.FriendsOnly);
        var user3 = new UserProfile("Виктор", new DateTime(2000, 7, 20));

        network.AddUser(user1);
        network.AddUser(user2);
        network.AddUser(user3);

        Console.WriteLine(user1.GetPublicInfo());
        Console.WriteLine(user2.GetPublicInfo());
        Console.WriteLine(user3.GetPublicInfo());

        user3.AddFriend();
        user3.AddPost();
        user3.AddPost();

        var mostActive = network.FindMostActiveUser();
        Console.WriteLine($"Самый активный: {mostActive?.Username}");
    }
}