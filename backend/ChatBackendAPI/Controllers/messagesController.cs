// 1. ADIM: using direktiflerinin tam olduğundan emin ol
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using ChatBackendAPI.Models; // Message modelinin bulunduğu namespace

namespace ChatBackendAPI.Controllers // Projenin namespace'i
{
    // Frontend'den gelen veriyi bu sınıfa map'leyeceğiz.
    public class MessageInputDto
    {
        public string UserName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    // AI servisine göndereceğimiz verinin formatı.
    public class SentimentRequest
    {
        public string[] data { get; set; } = Array.Empty<string>();
    }

    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly DatabaseContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public MessagesController(DatabaseContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        // POST isteği /api/messages adresine geldiğinde bu metot çalışacak
        [HttpPost]
        public async Task<ActionResult> PostMessage(MessageInputDto messageInput)
        {
            //Gelen veriyi doğrula ve veritabanı için hazırla
            if (messageInput == null || string.IsNullOrWhiteSpace(messageInput.UserName) || string.IsNullOrWhiteSpace(messageInput.Content))
            {
                return BadRequest("Kullanıcı adı ve mesaj içeriği boş olamaz.");
            }

            var newMessage = new Message
            {
                UserName = messageInput.UserName,
                Content = messageInput.Content,
                Timestamp = DateTime.UtcNow
            };

            //Mesajı veritabanına kaydet
            _context.Messages.Add(newMessage);
            await _context.SaveChangesAsync();

            //AI servisine istek atmak için bir HttpClient oluştur
            var httpClient = _httpClientFactory.CreateClient();

            // ----- GÜNCELLEME BAŞLANGICI -----
            // FastAPI entegrasyonu sonrası doğru API adresi "/api/predict" oldu.
            var aiServiceUrl = "https://silacatak-emotion-analysis-api.hf.space/api/predict";
            // ----- GÜNCELLEME SONU -----

            //AI servisinin beklediği formatta isteği hazırla
            var requestData = new SentimentRequest
            {
                data = new string[] { newMessage.Content }
            };

            //AI servisine isteği gönder ve cevabı bekle
            HttpResponseMessage response;
            try
            {
                response = await httpClient.PostAsJsonAsync(aiServiceUrl, requestData);
            }
            catch (Exception) // Eğer AI servisine ulaşılamazsa...
            {
                var basicResponse = new { id = newMessage.Id, user = newMessage.UserName, text = newMessage.Content, sentiment = "Analiz servisine ulaşılamadı", timestamp = newMessage.Timestamp };
                return Ok(basicResponse);
            }
            //Gelen cevabı işle
            string sentiment = "Analiz edilemedi";
            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync();
                try
                {
                    using var jsonDoc = JsonDocument.Parse(responseBody);
                    var dataArray = jsonDoc.RootElement.GetProperty("data");
                    var firstItem = dataArray[0];
                    sentiment = firstItem.GetProperty("label").GetString() ?? "Bilinmiyor";
                }
                catch (Exception ex) // Hatanın ne olduğunu görmek için ex değişkenini ekleyelim
                {
                    Console.WriteLine($"JSON PARSE HATASI: {ex.Message}");
                    sentiment = "Cevap formatı anlaşılamadı";
                }
            }
            else // Eğer cevap başarılı DEĞİLSE (404, 500, 422 gibi bir hata varsa)
            {
                var statusCode = response.StatusCode;
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine("-----------------------------------------");
                Console.WriteLine($"HUGGING FACE HATA KODU: {statusCode}");
                Console.WriteLine($"HUGGING FACE HATA İÇERİĞİ: {errorContent}");
                Console.WriteLine("-----------------------------------------");
                sentiment = $"AI Servis Hatası: {statusCode}";
            }
            //frontend'e gönderilecek son yanıtı hazırla
            var finalResponse = new
            {
                id = newMessage.Id,
                user = newMessage.UserName,
                text = newMessage.Content,
                sentiment = sentiment,
                timestamp = newMessage.Timestamp
            };
            //Başarılı bir şekilde son yanıtı Frontend'e gönder
            return Ok(finalResponse);
        }
    }
}

