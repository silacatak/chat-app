using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// CORS (Cross-Origin Resource Sharing) politikası ekliyoruz.
// Bu, Vercel'deki frontend'in Render'daki backend'e istek atabilmesi için ZORUNLUDUR.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

// SQLite veritabanı bağlantısını ekliyoruz. chat.db adında bir dosya oluşturacak.
builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Bu satır, projenin herhangi bir yerinde HttpClient talep edebilmesini sağlar.
builder.Services.AddHttpClient();
builder.Services.AddControllers();

var app = builder.Build();

// Eklediğimiz CORS politikasını uygulamaya dahil ediyoruz.
app.UseCors("AllowAllOrigins");

app.MapControllers();
app.Run();