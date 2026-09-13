using Microsoft.EntityFrameworkCore;
using VendingApi.Contexts;
using VendingApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("MssqlConnection");

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
               .AllowAnyHeader()
               .AllowAnyMethod();
    });
});
builder.Services.AddDbContext<RepositoryContextMSSQL>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RepositoryContextMSSQL>();
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();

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
}
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseCors("AllowVueApp");
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();