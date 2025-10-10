import React, { useState, useEffect, useRef } from "react";
import axios from "axios";
import "./chatwindow.css";

function ChatWindow() {
  const [messages, setMessages] = useState([]);
  const [nickname, setNickname] = useState("");
  const [text, setText] = useState("");
  const [isLoading, setIsLoading] = useState(false);

  const messageListRef = useRef(null);

  useEffect(() => {
    if (messageListRef.current) {
      messageListRef.current.scrollTop = messageListRef.current.scrollHeight;
    }
  }, [messages]);

  const handleSendMessage = async (e) => {
    e.preventDefault();

    if (!text.trim() || !nickname.trim()) {
      alert("Lütfen nickname ve mesaj girin!");
      return;
    }

    setIsLoading(true);

    // API URL'ini environment variable'dan al
    const API_URL = import.meta.env.VITE_API_URL || "http://localhost:5037";

    console.log("🌐 API URL:", API_URL);
    console.log("📤 Gönderilen veri:", { UserName: nickname, Content: text });

    // Optimistic UI: Mesajı hemen göster
    const optimisticMessage = {
      user: nickname,
      text: text,
      sentiment: "analiz ediliyor...",
      isOptimistic: true,
    };

    setMessages((prev) => [...prev, optimisticMessage]);
    setText("");

    try {
      const response = await axios.post(
        `${API_URL}/api/messages`,
        {
          UserName: nickname,
          Content: text,
        },
        {
          headers: {
            "Content-Type": "application/json",
          },
          timeout: 30000, // 30 saniye timeout
        }
      );

      console.log("✅ API Yanıtı:", response.data);

      // Backend'den gelen veriyle optimistic mesajı değiştir
      setMessages((prev) =>
        prev.map((msg) =>
          msg.isOptimistic && msg.text === text
            ? {
                user: response.data.user || nickname,
                text: response.data.text || text,
                sentiment: response.data.sentiment || "belirsiz",
              }
            : msg
        )
      );
    } catch (error) {
      console.error("❌ Mesaj gönderilirken hata:", error);

      // Hata detaylarını logla
      if (error.response) {
        console.error("📛 Response error:", error.response.data);
        console.error("📛 Status:", error.response.status);
      } else if (error.request) {
        console.error("📛 Request error:", error.request);
      } else {
        console.error("📛 Error:", error.message);
      }

      // Optimistic mesajı kaldır
      setMessages((prev) => prev.filter((msg) => !msg.isOptimistic));

      alert("Bir hata oluştu! Console'u kontrol edin (F12)");
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="chat-window">
      <div className="message-list" ref={messageListRef}>
        {messages.length === 0 && (
          <div
            style={{ textAlign: "center", color: "#999", marginTop: "50px" }}
          >
            Henüz mesaj yok. İlk mesajı gönderin! 👋
          </div>
        )}

        {messages.map((msg, index) => {
          const messageType = msg.user === nickname ? "sent" : "received";

          return (
            <div key={index} className={`message ${messageType}`}>
              {messageType === "received" && (
                <div className="user">{msg.user}</div>
              )}
              <div className="text">{msg.text}</div>
              {msg.sentiment && (
                <div className="sentiment">
                  {msg.sentiment === "analiz ediliyor..." ? "⏳ " : ""}
                  {msg.sentiment}
                </div>
              )}
            </div>
          );
        })}
      </div>

      <form className="message-input" onSubmit={handleSendMessage}>
        <input
          type="text"
          className="nickname-input"
          placeholder="Nickname"
          value={nickname}
          onChange={(e) => setNickname(e.target.value)}
          disabled={isLoading}
          required
        />
        <input
          type="text"
          className="text-input"
          placeholder="Mesajınızı yazın..."
          value={text}
          onChange={(e) => setText(e.target.value)}
          disabled={isLoading}
          required
        />
        <button type="submit" disabled={isLoading}>
          {isLoading ? "⏳" : "Gönder"}
        </button>
      </form>
    </div>
  );
}

export default ChatWindow;
