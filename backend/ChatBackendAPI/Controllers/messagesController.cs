using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
// Bu satırı SİL veya yorum yap:
// using ChatBackendAPI.Models;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly DatabaseContext _context;
    private readonly IHttpClientFactory _httpClientFactory;

    public MessagesController(DatabaseContext context, IHttpClientFactory httpClientFactory)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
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
        // Kullanıcı kontrolü
        var user = await _context.Users.FindAsync(request.UserId);
        if (user == null)
        {
            return NotFound("User not found");
        }

        // Yeni mesaj oluştur
        var message = new Message
        {
            UserId = request.UserId,
            Content = request.Content,
            SentimentScore = "neutral",
            SentimentValue = 0.0f,
            CreatedAt = DateTime.UtcNow
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        // AI servisi ile duygu analizi (opsiyonel - sonra ekleyeceğiz)
        // await AnalyzeSentimentAsync(message);

        var response = new
        {
            id = message.Id,
            userId = message.UserId,
            nickname = user.Nickname,
            content = message.Content,
            sentimentScore = message.SentimentScore,
            sentimentValue = message.SentimentValue,
            createdAt = message.CreatedAt
        };

        return CreatedAtAction(nameof(GetMessage), new { id = message.Id }, response);
    }
}

// Request DTO'ları
public class CreateMessageRequest
{
    public int UserId { get; set; }
    public string Content { get; set; } = string.Empty;
}