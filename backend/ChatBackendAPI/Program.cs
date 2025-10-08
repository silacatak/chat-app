using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// SQLite veritabanı bağlantısını ekliyoruz. chat.db adında bir dosya oluşturacak.
builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Yeni mesajları kaydetmek için POST endpoint'i
app.MapPost("/api/messages", async (Message message, DatabaseContext db) =>
{
    message.Timestamp = DateTime.UtcNow;
    db.Messages.Add(message);
    await db.SaveChangesAsync();
    return Results.Created($"/api/messages/{message.Id}", message);
});

// Test için tüm mesajları getiren GET endpoint'i
app.MapGet("/api/messages", async (DatabaseContext db) =>
    await db.Messages.ToListAsync());

app.Run();