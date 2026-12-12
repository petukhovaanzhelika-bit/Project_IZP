using Microsoft.EntityFrameworkCore;
using Project_IZP.ApiService;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=cosmic_focus.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Регистрация
app.MapPost("/api/register", async (UserProfile newUser, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(newUser.Username) || string.IsNullOrWhiteSpace(newUser.Password))
        return Results.BadRequest("Введите позывной и пароль!");

    var exists = await db.Users.AnyAsync(u => u.Username == newUser.Username);
    if (exists)
        return Results.BadRequest("Пилот с таким позывным уже зарегистрирован!");

    newUser.CoinsBalance = 0;
    newUser.ActiveShip = "🚀";
    newUser.OwnedShips = "🚀";
    db.Users.Add(newUser);
    await db.SaveChangesAsync();
    return Results.Ok(newUser);
});

// Вход
app.MapPost("/api/login", async (UserProfile loginData, AppDbContext db) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u =>
        u.Username == loginData.Username && u.Password == loginData.Password);

    return user is null ? Results.BadRequest("Неверный позывной или пароль!") : Results.Ok(user);
});

// Профиль
app.MapGet("/api/profile/{userId:int}", async (int userId, AppDbContext db) =>
{
    var user = await db.Users.FindAsync(userId);
    return user is not null ? Results.Ok(user) : Results.NotFound();
});

// Сохранение фокус-сессии
app.MapPost("/api/sessions", async (FocusSession session, AppDbContext db) =>
{
    session.StartTime = DateTime.Now;
    db.Sessions.Add(session);

    if (session.IsSuccess)
    {
        var user = await db.Users.FindAsync(session.UserId);
        if (user is not null)
        {
            user.CoinsBalance += 10;
        }
    }

    await db.SaveChangesAsync();
    return Results.Ok(session);
});

// История полетов
app.MapGet("/api/sessions/{userId:int}", async (int userId, AppDbContext db) =>
{
    var list = await db.Sessions
        .Where(s => s.UserId == userId)
        .OrderByDescending(s => s.StartTime)
        .ToListAsync();
    return Results.Ok(list);
});

// Покупка или экипировка корабля в ангаре
app.MapPost("/api/shop", async (ShopActionDto action, AppDbContext db) =>
{
    var user = await db.Users.FindAsync(action.UserId);
    if (user is null) return Results.NotFound();

    var ownedList = user.OwnedShips.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

    if (ownedList.Contains(action.ShipIcon))
    {
        // Если корабль уже куплен — просто выбираем его для полетов
        user.ActiveShip = action.ShipIcon;
    }
    else
    {
        // Если не куплен — проверяем баланс и списываем коины
        if (user.CoinsBalance < action.Price)
            return Results.BadRequest("Недостаточно космо-коинов!");

        user.CoinsBalance -= action.Price;
        ownedList.Add(action.ShipIcon);
        user.OwnedShips = string.Join(',', ownedList);
        user.ActiveShip = action.ShipIcon;
    }

    await db.SaveChangesAsync();
    return Results.Ok(user);
});

app.MapDefaultEndpoints();
app.Run();

public record ShopActionDto(int UserId, string ShipIcon, int Price);