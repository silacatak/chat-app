using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly DatabaseContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public MessagesController(
        DatabaseContext context,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    // GET: api/messages
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetMessages()
    {
        var messages = await _context.Messages
            .Include(m => m.User)
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => new
            {
                id = m.Id,
                userId = m.UserId,
                nickname = m.User != null ? m.User.Nickname : "",
                content = m.Content,
                sentimentScore = m.SentimentScore,
                sentimentValue = m.SentimentValue,
                createdAt = m.CreatedAt
            })
            .ToListAsync();

        return Ok(messages);
    }

    // GET: api/messages/5
    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetMessage(int id)
    {
        var message = await _context.Messages
            .Include(m => m.User)
            .Where(m => m.Id == id)
            .Select(m => new
            {
                id = m.Id,
                userId = m.UserId,
                nickname = m.User != null ? m.User.Nickname : "",
                content = m.Content,
                sentimentScore = m.SentimentScore,
                sentimentValue = m.SentimentValue,
                createdAt = m.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (message == null)
        {
            return NotFound();
        }

        return Ok(message);
    }

    // POST: api/messages
    [HttpPost]
    public async Task<ActionResult<object>> CreateMessage([FromBody] CreateMessageRequest request)
    {
        try
        {
            // 1. Kullanıcıyı bul veya oluştur
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Nickname == request.UserName);

            if (user == null)
            {
                // Yeni kullanıcı oluştur
                user = new User
                {
                    Nickname = request.UserName,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }

            // 2. Yeni mesaj oluştur
            var message = new Message
            {
                UserId = user.Id,
                Content = request.Content,
                SentimentScore = "analiz ediliyor...",
                SentimentValue = 0.0f,
                CreatedAt = DateTime.UtcNow
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            // 3. AI servisi ile duygu analizi yap
            await AnalyzeSentimentAsync(message);

            // 4. Response döndür
            var response = new
            {
                user = user.Nickname,
                text = message.Content,
                sentiment = message.SentimentScore
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Hata: {ex.Message}");
            return StatusCode(500, new { error = "Mesaj gönderilemedi", detail = ex.Message });
        }
    }

    // Duygu analizi fonksiyonu
    private async Task AnalyzeSentimentAsync(Message message)
    {
        try
        {
            var aiServiceUrl = _configuration["AiServiceUrl"] ??
                              Environment.GetEnvironmentVariable("AI_SERVICE_URL") ??
                              "https://your-huggingface-space.hf.space";

            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(30);

            var payload = new
            {
                data = new[] { message.Content }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                System.Text.Encoding.UTF8,
                "application/json"
            );

            var response = await client.PostAsync($"{aiServiceUrl}/api/predict", content);

            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<GradioResponse>(jsonResponse);

                if (result?.data != null && result.data.Length > 0)
                {
                    var confidences = result.data[0].confidences;
                    if (confidences != null && confidences.Count > 0)
                    {
                        // En yüksek skora sahip duyguyu bul
                        var topSentiment = confidences
                            .OrderByDescending(c => c.confidence)
                            .FirstOrDefault();

                        if (topSentiment != null)
                        {
                            message.SentimentScore = MapSentimentLabel(topSentiment.label);
                            message.SentimentValue = topSentiment.confidence;
                            await _context.SaveChangesAsync();
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine($"⚠️ AI servis hatası: {response.StatusCode}");
                message.SentimentScore = "analiz başarısız";
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Duygu analizi hatası: {ex.Message}");
            message.SentimentScore = "hata";
            await _context.SaveChangesAsync();
        }
    }

    // Sentiment etiketlerini Türkçe'ye çevir
    private string MapSentimentLabel(string label)
    {
        return label?.ToLower() switch
        {
            "positive" => "pozitif",
            "negative" => "negatif",
            "neutral" => "nötr",
            _ => label ?? "belirsiz"
        };
    }
}

// Request DTO
public class CreateMessageRequest
{
    public string UserName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

// Gradio API response modelleri
public class GradioResponse
{
    public GradioData[]? data { get; set; }
}

public class GradioData
{
    public List<Confidence>? confidences { get; set; }
}

public class Confidence
{
    public string label { get; set; } = string.Empty;
    public float confidence { get; set; }
}