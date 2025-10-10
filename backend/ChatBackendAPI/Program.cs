using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ===========================================
// PORT AYARI - Render için
// ===========================================
// Render otomatik PORT değişkeni atar
var port = Environment.GetEnvironmentVariable("PORT") ?? "5037";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

Console.WriteLine($"🔌 Port: {port}");

// ===========================================
// VERİTABANI YAPISI
// ===========================================
// Render ortamını tespit et
var isRender = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RENDER"));

// Render'da /var/data kullan, yerel'de proje klasörü
var dbPath = isRender
    ? "/var/data/chat.db"
    : Path.Combine(Directory.GetCurrentDirectory(), "chat.db");

var connectionString = $"Data Source={dbPath}";
Console.WriteLine($"📁 Veritabanı yolu: {dbPath}");
Console.WriteLine($"🌍 Ortam: {(isRender ? "RENDER (Production)" : "Local (Development)")}");

builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlite(connectionString));

// ===========================================
// SERVİSLER
// ===========================================
builder.Services.AddHttpClient();
builder.Services.AddControllers();

// JSON serileştirme ayarları (döngüsel referans hatası önleme)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// ===========================================
// CORS - Frontend bağlantısı için
// ===========================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ===========================================
// UYGULAMA OLUŞTUR
// ===========================================
var app = builder.Build();

// ===========================================
// VERİTABANINI OLUŞTUR
// ===========================================
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        // Render için dizin oluştur
        if (isRender)
        {
            var directory = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
                Console.WriteLine($"📁 Dizin oluşturuldu: {directory}");
            }
        }

        // Veritabanını oluştur (migration kullanmadan)
        db.Database.EnsureCreated();

        Console.WriteLine("✅ Veritabanı hazır!");

        // İstatistik
        try
        {
            var userCount = db.Users.Count();
            var messageCount = db.Messages.Count();
            Console.WriteLine($"📊 Kullanıcı: {userCount} | Mesaj: {messageCount}");
        }
        catch
        {
            // İlk çalıştırmada tablo boş olabilir
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Veritabanı hatası: {ex.Message}");
        if (ex.InnerException != null)
        {
            Console.WriteLine($"   Detay: {ex.InnerException.Message}");
        }
    }
}

// ===========================================
// MİDDLEWARE'LER
// ===========================================
// CORS'u aktif et (en üstte olmalı)
app.UseCors("AllowAll");

// Controller'ları map et
app.MapControllers();

// Root endpoint (API çalışıyor mu kontrolü)
app.MapGet("/", () => new
{
    status = "online",
    message = "Chat Backend API",
    version = "1.0.0",
    timestamp = DateTime.UtcNow,
    endpoints = new[]
    {
        "GET  /api/users",
        "POST /api/users",
        "GET  /api/messages",
        "POST /api/messages"
    }
});

// Health check endpoint (Render için)
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

// ===========================================
// BAŞLATMA MESAJLARI
// ===========================================
Console.WriteLine("");
Console.WriteLine("🚀 API başlatıldı!");
Console.WriteLine($"🌐 URL: http://0.0.0.0:{port}");
Console.WriteLine("");
Console.WriteLine("📋 Endpoint'ler:");
Console.WriteLine("   GET  / (API bilgisi)");
Console.WriteLine("   GET  /health (Sağlık kontrolü)");
Console.WriteLine("   GET  /api/users");
Console.WriteLine("   POST /api/users");
Console.WriteLine("   GET  /api/messages");
Console.WriteLine("   POST /api/messages");
Console.WriteLine("");

app.Run();
