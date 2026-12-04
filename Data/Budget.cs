using Microsoft.EntityFrameworkCore;

public class BudgetMonth
{
    public int Id { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal Money { get; set; }
    public List<Category> Categories { get; set; } = new();

    public string Key => $"{Year}-{Month:00}";
    public string Label => new DateTime(Year, Month, 1).ToString("MMMM yyyy");
    public string ShortLabel => new DateTime(Year, Month, 1).ToString("MMM yy");
}

public class Category
{
    public int Id { get; set; }
    public int MonthId { get; set; }
    public string Name { get; set; } = "";
    public List<Item> Items { get; set; } = new();

    public decimal Total => Items.Sum(i => i.Amount);
}

public class Item
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = "";
    public decimal Amount { get; set; }
}

public class BudgetDb : DbContext
{
    public BudgetDb(DbContextOptions<BudgetDb> options) : base(options) { }

    public DbSet<BudgetMonth> Months => Set<BudgetMonth>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Item> Items => Set<Item>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<BudgetMonth>().HasIndex(x => new { x.Year, x.Month }).IsUnique();
    }
}
