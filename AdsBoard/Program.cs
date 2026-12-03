using AdsBoard.Data;
using AdsBoard.Models;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace AdsBoard;

internal static class Program
{
    public static IServiceProvider Services { get; private set; } = null!;

    [STAThread]
    public static void Main(string[] args)
    {
        var services = new ServiceCollection();

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite("Data Source=adsboard.db"));

        Services = services.BuildServiceProvider();

        using (var scope = Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            if (!db.Categories.Any())
            {
                db.Categories.AddRange(
                    new Category { Name = "Электроника" },
                    new Category { Name = "Одежда и обувь" },
                    new Category { Name = "Мебель" },
                    new Category { Name = "Транспорт" },
                    new Category { Name = "Услуги" });
                db.SaveChanges();

                var электроника = db.Categories.First(c => c.Name == "Электроника");
                var мебель = db.Categories.First(c => c.Name == "Мебель");

                db.Listings.AddRange(
                    new Listing
                    {
                        Title = "iPhone 12, 128 ГБ",
                        Description = "Состояние отличное, все в комплекте. Торг уместен.",
                        Price = 35000,
                        Phone = "+7 900 000-00-00",
                        CategoryId = электроника.Id
                    },
                    new Listing
                    {
                        Title = "Кресло компьютерное",
                        Description = "Почти новое, куплено полгода назад.",
                        Price = 6000,
                        Phone = "+7 900 111-11-11",
                        CategoryId = мебель.Id
                    });
                db.SaveChanges();
            }
        }

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
