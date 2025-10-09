import React, { useState, useEffect, useRef } from "react";
import axios from "axios";
import "./chatwindow.css";

function ChatWindow() {
  // Başlangıç state'ini boş bir dizi olarak ayarlıyoruz
  const [messages, setMessages] = useState([]);

  const [nickname, setNickname] = useState("");
  const [text, setText] = useState("");
  const [isLoading, setIsLoading] = useState(false);

  // Mesaj listesinin en altına otomatik olarak kaydırmak için ref
  const messageListRef = useRef(null);

  useEffect(() => {
    // messages state'i her güncellendiğinde, scroll'u en alta kaydır
    if (messageListRef.current) {
      messageListRef.current.scrollTop = messageListRef.current.scrollHeight;
    }
  }, [messages]);

  const handleSendMessage = async (e) => {
    // Formun sayfayı yenilemesini engelle
    e.preventDefault();
    if (!text.trim() || !nickname.trim()) return;

    setIsLoading(true);

    const API_URL = import.meta.env.VITE_API_URL + "/api/messages";

    // Optimistic UI: Mesajı API'den cevap gelmeden ekranda göster
    const optimisticMessage = {
      user: nickname,
      text,
      sentiment: "analiz ediliyor...",
    };
    setMessages((prev) => [...prev, optimisticMessage]);
    setText("");

    try {
      const response = await axios.post(API_URL, {
        UserName: nickname,
        Content: text,
      });

      const analyzedMessage = response.data;

      // Gelen gerçek veriyle optimistic mesajı değiştir
      setMessages((prev) =>
        prev.map((msg) => (msg === optimisticMessage ? analyzedMessage : msg))
      );
    } catch (error) {
      console.error("Mesaj gönderilirken hata oluştu:", error);
      // Hata durumunda optimistic mesajı kaldırabilir veya hata mesajı gösterebilirsin
      setMessages((prev) => prev.filter((msg) => msg !== optimisticMessage));
      alert("Bir hata oluştu, mesaj gönderilemedi.");
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="chat-window">
      <div className="message-list" ref={messageListRef}>
        {messages.map((msg, index) => {
          // Mesajın mevcut kullanıcı tarafından mı gönderildiğini kontrol et
          const messageType = msg.user === nickname ? "sent" : "received";

          return (
            <div key={index} className={`message ${messageType}`}>
              {/* Gönderilen mesajda kendi rumuzunu tekrar göstermeye gerek yok */}
              {messageType === "received" && (
                <div className="user">{msg.user}</div>
              )}
              <div className="text">{msg.text}</div>
              {msg.sentiment && (
                <div className="sentiment">({msg.sentiment})</div>
              )}
            </div>
          );
        })}
      </div>

      <form className="message-input" onSubmit={handleSendMessage}>
        <input
          type="text"
          className="nickname-input"
          placeholder="NickName giriniz"
          value={nickname}
          onChange={(e) => setNickname(e.target.value)}
          required
        />
        <input
          type="text"
          className="text-input"
          placeholder="Mesajınızı yazın..."
          value={text}
          onChange={(e) => setText(e.target.value)}
          required
        />
        <button type="submit" disabled={isLoading}>
          {isLoading ? "..." : "Gönder"}
        </button>
      </form>
    </div>
  );
}

export default ChatWindow;
