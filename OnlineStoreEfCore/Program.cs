using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = System.Text.Encoding.UTF8;

using var db = new AppDbContext();


db.Database.EnsureCreated();

while (true)
{
    Console.WriteLine("\n=== Інтернет-магазин EF Core ===");
    Console.WriteLine("1. Вивести всі продукти з категоріями (Include)");
    Console.WriteLine("2. Вивести всі замовлення з позиціями (Include)");
    Console.WriteLine("3. Вивести всі замовлення з позиціями і назвами продуктів (ThenInclude)");
    Console.WriteLine("4. Вивести категорії та кількість продуктів");
    Console.WriteLine("5. Вивести конкретне замовлення за Id з повною інформацією");
    Console.WriteLine("6. Вивести замовлення, де сума більше 1000 грн");
    Console.WriteLine("7. Порівняти Include і запит без Include");
    Console.WriteLine("0. Вийти");
    Console.Write("Ваш вибір: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            ShowProductsWithCategories();
            break;

        case "2":
            ShowOrdersWithItems();
            break;

        case "3":
            ShowOrdersWithItemsAndProducts();
            break;

        case "4":
            ShowCategoriesWithProductCount();
            break;

        case "5":
            ShowOrderByIdFullInfo();
            break;

        case "6":
            ShowOrdersWhereTotalMoreThan1000();
            break;

        case "7":
            CompareIncludeAndWithoutInclude();
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Невірний вибір.");
            break;
    }
}

// Запит 1
static void ShowProductsWithCategories()
{
    using var db = new AppDbContext();

    var products = db.Products
        .Include(p => p.Category)
        .ToList();

    Console.WriteLine("\n=== Продукти з категоріями ===");

    foreach (var product in products)
    {
        Console.WriteLine(
            $"ID: {product.Id} | Назва: {product.Name} | Ціна: {product.Price} грн | Категорія: {product.Category?.Name}"
        );
    }
}

// Запит 2
static void ShowOrdersWithItems()
{
    using var db = new AppDbContext();

    var orders = db.Orders
        .Include(o => o.OrderItems)
        .ToList();

    Console.WriteLine("\n=== Замовлення з позиціями ===");

    foreach (var order in orders)
    {
        Console.WriteLine($"\nЗамовлення #{order.Id}");
        Console.WriteLine($"Клієнт: {order.CustomerName}");
        Console.WriteLine($"Дата: {order.OrderDate:dd.MM.yyyy}");

        foreach (var item in order.OrderItems)
        {
            Console.WriteLine($"  ProductId: {item.ProductId} | Кількість: {item.Quantity}");
        }
    }
}

// Запит 3
static void ShowOrdersWithItemsAndProducts()
{
    using var db = new AppDbContext();

    var orders = db.Orders
        .Include(o => o.OrderItems)
        .ThenInclude(oi => oi.Product)
        .ToList();

    Console.WriteLine("\n=== Замовлення з позиціями і назвами продуктів ===");

    foreach (var order in orders)
    {
        Console.WriteLine($"\nЗамовлення #{order.Id}");
        Console.WriteLine($"Клієнт: {order.CustomerName}");
        Console.WriteLine($"Дата: {order.OrderDate:dd.MM.yyyy}");

        foreach (var item in order.OrderItems)
        {
            Console.WriteLine(
                $"  Продукт: {item.Product?.Name} | Ціна: {item.Product?.Price} грн | Кількість: {item.Quantity}"
            );
        }
    }
}

// Запит 4
static void ShowCategoriesWithProductCount()
{
    using var db = new AppDbContext();

    var categories = db.Categories
        .Include(c => c.Products)
        .ToList();

    Console.WriteLine("\n=== Категорії та кількість продуктів ===");

    foreach (var category in categories)
    {
        Console.WriteLine(
            $"Категорія: {category.Name} | Кількість продуктів: {category.Products.Count}"
        );
    }
}

// Запит 5
static void ShowOrderByIdFullInfo()
{
    using var db = new AppDbContext();

    Console.Write("Введіть ID замовлення: ");
    int id = int.Parse(Console.ReadLine() ?? "0");

    var order = db.Orders
        .Include(o => o.OrderItems)
        .ThenInclude(oi => oi.Product)
        .ThenInclude(p => p.Category)
        .FirstOrDefault(o => o.Id == id);

    if (order == null)
    {
        Console.WriteLine("Замовлення не знайдено.");
        return;
    }

    Console.WriteLine($"\n=== Повна інформація про замовлення #{order.Id} ===");
    Console.WriteLine($"Клієнт: {order.CustomerName}");
    Console.WriteLine($"Дата: {order.OrderDate:dd.MM.yyyy}");

    decimal total = 0;

    foreach (var item in order.OrderItems)
    {
        decimal itemTotal = item.Quantity * item.Product!.Price;
        total += itemTotal;

        Console.WriteLine(
            $"  Продукт: {item.Product.Name} | Категорія: {item.Product.Category?.Name} | Ціна: {item.Product.Price} грн | Кількість: {item.Quantity} | Сума: {itemTotal} грн"
        );
    }

    Console.WriteLine($"Загальна сума: {total} грн");
}

// Запит 6
static void ShowOrdersWhereTotalMoreThan1000()
{
    using var db = new AppDbContext();

    var orders = db.Orders
        .Include(o => o.OrderItems)
        .ThenInclude(oi => oi.Product)
        .ToList()
        .Select(o => new
        {
            Order = o,
            Total = o.OrderItems.Sum(oi => oi.Quantity * oi.Product!.Price)
        })
        .Where(x => x.Total > 1000)
        .ToList();

    Console.WriteLine("\n=== Замовлення, де сума більше 1000 грн ===");

    foreach (var item in orders)
    {
        Console.WriteLine(
            $"Замовлення #{item.Order.Id} | Клієнт: {item.Order.CustomerName} | Дата: {item.Order.OrderDate:dd.MM.yyyy} | Сума: {item.Total} грн"
        );
    }
}

// Додаткове завдання
static void CompareIncludeAndWithoutInclude()
{
    using var db = new AppDbContext();

    Console.WriteLine("\n=== Варіант 1: з Include ===");

    var productsWithInclude = db.Products
        .Include(p => p.Category)
        .ToList();

    foreach (var product in productsWithInclude)
    {
        Console.WriteLine(
            $"Продукт: {product.Name} | Категорія: {product.Category?.Name}"
        );
    }

    Console.WriteLine("\n=== Варіант 2: без Include, через окремі запити ===");

    var productsWithoutInclude = db.Products.ToList();

    foreach (var product in productsWithoutInclude)
    {
        var category = db.Categories.FirstOrDefault(c => c.Id == product.CategoryId);

        Console.WriteLine(
            $"Продукт: {product.Name} | Категорія: {category?.Name}"
        );
    }


}

public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public List<Product> Products { get; set; } = new();
}

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public decimal Price { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public List<OrderItem> OrderItems { get; set; } = new();
}

public class Order
{
    public int Id { get; set; }

    public DateTime OrderDate { get; set; }

    public string CustomerName { get; set; } = "";

    public List<OrderItem> OrderItems { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public Order? Order { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public int Quantity { get; set; }
}

public class AppDbContext : DbContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=online_store.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>()
            .HasMany(c => c.Products)
            .WithOne(p => p.Category)
            .HasForeignKey(p => p.CategoryId);

        modelBuilder.Entity<Order>()
            .HasMany(o => o.OrderItems)
            .WithOne(oi => oi.Order)
            .HasForeignKey(oi => oi.OrderId);

        modelBuilder.Entity<Product>()
            .HasMany(p => p.OrderItems)
            .WithOne(oi => oi.Product)
            .HasForeignKey(oi => oi.ProductId);

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Електроніка" },
            new Category { Id = 2, Name = "Одяг" },
            new Category { Id = 3, Name = "Продукти харчування" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Ноутбук", Price = 25000m, CategoryId = 1 },
            new Product { Id = 2, Name = "Комп'ютерна миша", Price = 450m, CategoryId = 1 },
            new Product { Id = 3, Name = "Клавіатура", Price = 900m, CategoryId = 1 },
            new Product { Id = 4, Name = "Монітор", Price = 6200m, CategoryId = 1 },
            new Product { Id = 5, Name = "Футболка", Price = 350m, CategoryId = 2 },
            new Product { Id = 6, Name = "Джинси", Price = 1200m, CategoryId = 2 },
            new Product { Id = 7, Name = "Кава", Price = 280m, CategoryId = 3 },
            new Product { Id = 8, Name = "Шоколад", Price = 95m, CategoryId = 3 }
        );

        modelBuilder.Entity<Order>().HasData(
            new Order
            {
                Id = 1,
                OrderDate = new DateTime(2026, 6, 1),
                CustomerName = "Іван Петренко"
            },
            new Order
            {
                Id = 2,
                OrderDate = new DateTime(2026, 6, 2),
                CustomerName = "Олена Коваль"
            },
            new Order
            {
                Id = 3,
                OrderDate = new DateTime(2026, 6, 3),
                CustomerName = "Андрій Шевченко"
            }
        );

        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem { Id = 1, OrderId = 1, ProductId = 1, Quantity = 1 },
            new OrderItem { Id = 2, OrderId = 1, ProductId = 2, Quantity = 2 },

            new OrderItem { Id = 3, OrderId = 2, ProductId = 5, Quantity = 2 },
            new OrderItem { Id = 4, OrderId = 2, ProductId = 6, Quantity = 1 },
            new OrderItem { Id = 5, OrderId = 2, ProductId = 7, Quantity = 3 },

            new OrderItem { Id = 6, OrderId = 3, ProductId = 8, Quantity = 5 },
            new OrderItem { Id = 7, OrderId = 3, ProductId = 3, Quantity = 1 },
            new OrderItem { Id = 8, OrderId = 3, ProductId = 4, Quantity = 1 }
        );
    }
}