using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BudgetManagerApp.Pages;

public class IndexModel : PageModel
{
    private readonly BudgetDb _db;
    public IndexModel(BudgetDb db) => _db = db;

    public List<BudgetMonth> Months { get; private set; } = new();
    public BudgetMonth Current { get; private set; } = null!;
    public decimal Spent => Current.Categories.Sum(c => c.Total);
    public decimal Left => Current.Money - Spent;

    private static readonly string[] DefaultCategories = { "Personal", "Debt", "Cards", "Bills" };

    public async Task OnGetAsync(string? m)
    {
        Months = await LoadMonthsAsync();
        if (Months.Count == 0)
        {
            var t = DateTime.Today;
            _db.Months.Add(NewMonth(t.Year, t.Month, DefaultCategories, 0));
            await _db.SaveChangesAsync();
            Months = await LoadMonthsAsync();
        }

        var id = (Months.FirstOrDefault(x => x.Key == m) ?? Months[^1]).Id;
        Current = await _db.Months
            .Include(x => x.Categories).ThenInclude(c => c.Items)
            .SingleAsync(x => x.Id == id);
    }

    public async Task<IActionResult> OnPostMoneyAsync(string m, decimal money)
    {
        var mo = await FindAsync(m);
        if (mo != null) { mo.Money = money; await _db.SaveChangesAsync(); }
        return RedirectToPage(new { m });
    }

    public async Task<IActionResult> OnPostAddItemAsync(string m, int categoryId, string name, decimal amount)
    {
        if (amount > 0 && !string.IsNullOrWhiteSpace(name) && await _db.Categories.AnyAsync(c => c.Id == categoryId))
        {
            _db.Items.Add(new Item { CategoryId = categoryId, Name = Trim(name, 40), Amount = amount });
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { m });
    }

    public async Task<IActionResult> OnPostDeleteItemAsync(string m, int id)
    {
        var item = await _db.Items.FindAsync(id);
        if (item != null) { _db.Items.Remove(item); await _db.SaveChangesAsync(); }
        return RedirectToPage(new { m });
    }

    public async Task<IActionResult> OnPostAddCategoryAsync(string m, string name)
    {
        var mo = await FindAsync(m);
        if (mo != null && !string.IsNullOrWhiteSpace(name))
        {
            _db.Categories.Add(new Category { MonthId = mo.Id, Name = Trim(name, 30) });
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { m });
    }

    public async Task<IActionResult> OnPostDeleteCategoryAsync(string m, int id)
    {
        var cat = await _db.Categories.Include(c => c.Items).FirstOrDefaultAsync(c => c.Id == id);
        if (cat != null) { _db.Categories.Remove(cat); await _db.SaveChangesAsync(); }
        return RedirectToPage(new { m });
    }

    public async Task<IActionResult> OnPostAddMonthAsync(string m)
    {
        var last = await _db.Months
            .Include(x => x.Categories).ThenInclude(c => c.Items)
            .OrderByDescending(x => x.Year).ThenByDescending(x => x.Month)
            .FirstAsync();

        var next = new DateTime(last.Year, last.Month, 1).AddMonths(1);
        var carry = Math.Max(last.Money - last.Categories.Sum(c => c.Total), 0);
        var names = last.Categories.OrderBy(c => c.Id).Select(c => c.Name);

        var created = NewMonth(next.Year, next.Month, names, carry);
        _db.Months.Add(created);
        await _db.SaveChangesAsync();
        return RedirectToPage(new { m = created.Key });
    }

    private Task<List<BudgetMonth>> LoadMonthsAsync() =>
        _db.Months.OrderBy(x => x.Year).ThenBy(x => x.Month).ToListAsync();

    private async Task<BudgetMonth?> FindAsync(string m)
    {
        var p = m.Split('-');
        if (p.Length != 2 || !int.TryParse(p[0], out var y) || !int.TryParse(p[1], out var mo)) return null;
        return await _db.Months.FirstOrDefaultAsync(x => x.Year == y && x.Month == mo);
    }

    private static BudgetMonth NewMonth(int year, int month, IEnumerable<string> names, decimal money) => new()
    {
        Year = year, Month = month, Money = money,
        Categories = names.Select(n => new Category { Name = n }).ToList()
    };

    private static string Trim(string s, int max) => s.Trim().Length > max ? s.Trim()[..max] : s.Trim();

    public async Task<IActionResult> OnPostDeleteMonthAsync(string m)
{
    var mo = await FindAsync(m);
    if (mo == null || await _db.Months.CountAsync() <= 1)
        return RedirectToPage(new { m });

    var full = await _db.Months
        .Include(x => x.Categories).ThenInclude(c => c.Items)
        .SingleAsync(x => x.Id == mo.Id);

    _db.Months.Remove(full);
    await _db.SaveChangesAsync();

    // Go to the previous month, or the first one if there is none before it
    var months = await LoadMonthsAsync();
    var target = months.LastOrDefault(x => string.CompareOrdinal(x.Key, m) < 0) ?? months[0];
    return RedirectToPage(new { m = target.Key });
}
}
