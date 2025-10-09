using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- Render için Veritabanı Yapılandırması ---
// Render'ın kalıcı diskine (persistent disk) veritabanı dosyasının yolunu belirliyoruz.
var dbPath = "/var/data/chat.db";
var connectionString = $"Data Source={dbPath}";
builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlite(connectionString));

// Bu satır, projenin herhangi bir yerinde HttpClient talep edebilmesini sağlar.
builder.Services.AddHttpClient();
builder.Services.AddControllers();

// --- Vercel'deki Frontend'den Gelen İsteklere İzin Verme (CORS) ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVercelApp",
        policy =>
        {
            policy.WithOrigins("https://*.vercel.app", "http://localhost:5173") // Hem Vercel'i hem de yerel testi ekliyoruz.
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});


var app = builder.Build();

// CORS politikasını uygulamaya ekliyoruz.
app.UseCors("AllowVercelApp");

app.MapControllers();

// --- Uygulama Başladığında Veritabanını Otomatik Oluştur/Güncelle ---
// Bu blok, uygulama her başladığında en son "migration" dosyasını
// veritabanına uygulayarak şemanın her zaman güncel kalmasını sağlar.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
    dbContext.Database.Migrate();
}

app.Run();
