namespace ChatBackendAPI.Models
{
    public class Message
    {
        // Veritabanında her mesajı benzersiz kılan anahtar.
        // Entity Framework bunu otomatik olarak artan bir sayı yapacaktır.
        public int Id { get; set; }

        // Null olmaması gerektiği için 'string' tipini kullanmak daha doğrudur.
        public required string UserName { get; set; }

        // Mesajın içeriği.
        // Bu alanın da boş olmaması gerekir.
        public required string Content { get; set; }

        // Mesajın oluşturulma zamanı.
        // Varsayılan olarak şu anki UTC zamanını atamak,
        // sizin manuel olarak atama yapmanızı engeller ve tutarlılık sağlar.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime Timestamp { get; internal set; }
    }
}