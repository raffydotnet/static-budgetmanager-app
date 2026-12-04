# Budget Manager

A simple budget tracker built with ASP.NET Core (Razor Pages). You set how much money you have for the month, add your spending under categories, and it shows what you've spent and what's left.

## What it does

- One tab per month, shown in a bar at the bottom. Add the next month with **+**, or remove one you don't need.
- Each month shows three numbers: **Current Money**, **Total Spend**, and **Money Left**.
- Spending is grouped into categories (Personal, Debt, Cards, Bills to start). You can add or delete categories.
- Add items to a category with a name and an amount. Each category shows its own total.
- A new month copies your categories and starts with last month's leftover money.

## Run it on your computer

You need the [.NET SDK](https://dotnet.microsoft.com/download) (the project targets .NET 10).

```
git clone https://github.com/raffydotnet/BudgetManagerApp.git
cd BudgetManagerApp
dotnet run
```

Open the address it prints in the terminal (something like `http://localhost:5000`).

Your data is saved in a SQLite file called `budget.db`, created the first time you run the app. Copy that file if you want a backup. It's listed in `.gitignore`, so it won't be uploaded to GitHub.

## About the static version

ASP.NET needs a server that can run .NET, and hosts like Vercel don't support that. Deploying this project there just gives a 404 error.

So there's also a **static version**: a single `index.html` with the same features, written in plain HTML, CSS, and JavaScript. It can be hosted anywhere, including Vercel, with no server.

The difference is where your data lives:

| | ASP.NET version | Static version |
|---|---|---|
| Runs on | Your computer or a .NET host | Any static host |
| Data saved in | `budget.db` (SQLite) | Your browser (local storage) |
| Who sees the data | Everyone who opens the site (no login) | Only you, on that browser |
| Same data on phone and laptop | Yes, if hosted | No, each browser has its own copy |
| Data lost when | You delete `budget.db` | You clear site data or use a private window |

Use the ASP.NET version if you want your data kept in a file you control. Use the static version if you just want something online that works without a server.

The ASP.NET version has no login. If you host it publicly, everyone who visits shares the same budget.

## Project layout

```
BudgetManagerApp/
├── Data/Budget.cs              Models and database setup
├── Pages/
│   ├── Index.cshtml.cs         Page logic (add, delete, months)
│   └── Shared/_Layout.cshtml   Page wrapper
├── wwwroot/css/site.css        Styles
├── Program.cs                  App startup
└── budget.db                   Created on first run (not in git)
└── Index.cshtml                The static page
```

## Built with

- ASP.NET Core Razor Pages
- Entity Framework Core with SQLite
- Plain CSS, no frameworks

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.

## Author

Moh’d Al-raffy Macaindig
[GitHub](https://github.com/raffydotnet) · [Email](mailto:macaindig.ma@gmail.com)
