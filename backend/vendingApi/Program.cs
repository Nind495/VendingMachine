
using VendingApi.Contexts;
using VendingApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<RepositoryContext>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
               .AllowAnyHeader()
               .AllowAnyMethod();
    });
});

var app = builder.Build();

/*using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RepositoryContext>();
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
  
    if (!db.Drinks.Any())
    {
        Drink drink = new Drink { Name = "test", Count = 15, Price = 67 };
        db.Drinks.Add(drink);
    }

    if (!db.Coins.Any())
    {
      List<Coin> coins =
      [
          new Coin { Denomination = 1, Count = 0, IsBlocked = false },
            new Coin { Denomination = 2, Count = 0, IsBlocked = false },
            new Coin { Denomination = 5, Count = 0, IsBlocked = false },
            new Coin { Denomination = 10, Count = 0, IsBlocked = false },
       ];
      db.Coins.AddRange(coins);
    }

    db.SaveChanges();
}*/

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseCors("AllowVueApp");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();