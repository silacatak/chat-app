# 💬 Chat & Sentiment Analysis

Gerçek zamanlı mesajlaşma ve AI duygu analizi yapan full-stack web + mobil uygulaması.

---

## 📋 Genel Bilgiler

**Teknolojiler:**
- Frontend: React.js + Vercel
- Backend: .NET Core 6.0 + SQLite + Render
- AI: Python + Hugging Face + Gradio
- Mobil: React Native CLI (⚠️ Beta)

---

## 🚀 Live Demo

| Bileşen | Link |
|---------|------|
| 🌐 Web Chat | https://chat-app-git-main-silas-projects-a300ccd2.vercel.app |
| 🔧 Backend API |https://chat-app-wwhz.onrender.com|
| 🤖 AI Service | https://huggingface.co/spaces/silacatak/emotion-analysis-api |

---

## 📁 Proje Yapısı

```
chat-sentiment-app/
├── frontend/              # React Web App
│   ├── src/components/
│   ├── src/services/      # API çağrıları (Elle yazılmış)
│   └── package.json
│
├── backend/               # .NET Core API
│   ├── Controllers/       # Endpoints
│   ├── Services/          # AI entegrasyonu (Elle yazılmış)
│   ├── Models/
│   └── Data/
│
├── ai-service/            # Python Sentiment API
│   ├── app.py            # Gradio (Elle yazılmış)
│   └── requirements.txt
│
└── mobil_uygulama/        # React Native (⚠️ Beta - AI)
    ├── src/screens/
    ├── src/services/
    └── package.json
```

---

## 🔧 Kurulum

### 1. AI Servisi (Hugging Face Spaces)

Hugging Face Spaces'te yeni Space oluştur → Docker SDK seçin → `ai-service/` dosyalarını upload et

### 2. Backend (.NET)

```bash
cd backend
dotnet restore
dotnet ef database update
dotnet run
```

**Render.com Deploy:**
- GitHub repo bağla
- Build: `dotnet publish -c Release`
- Environment: `AI_SERVICE_URL=https://huggingface.co/spaces/.../`

### 3. Frontend (React)

```bash
cd frontend
npm install
echo "REACT_APP_API_URL=https://chat-sentiment-api.onrender.com" > .env
npm start
```

**Vercel Deploy:** `vercel` komutu

### 4. Mobil (React Native)

```bash
cd mobil_uygulama
npm install
npx react-native run-android
```

---

## 📝 Kod Hakimiyeti

### Elle Yazılan Kod

| Dosya | İşlevi |
|-------|--------|
| `frontend/src/services/api.js` | API çağrıları  |
| `backend/Services/SentimentService.cs` | AI servisine istek gönderme |
| `ai-service/app.py` | Gradio API ve model loading |

### AI Tarafından Yazılan Kod

| Dosya | İçerik |
|-------|--------|
| `frontend/src/components/` | UI bileşenleri ve stilleri |
| `mobil_uygulama/` | Tüm mobil ekranları |
| `backend/Models/` | Entity modelleri |

---

## 🔌 API Endpoints

```
POST   /api/users/register          → Kullanıcı kaydı
POST   /api/messages                → Mesaj gönder
GET    /api/messages?limit=50       → Mesajları getir
```

---

## 📊 Duygu Analizi

| Duygu | Emoji | Renk |
|-------|-------|------|
| Positive | 😊 | Green |
| Neutral | 😐 | Gray |
| Negative | 😞 | Red |

---

## 🚨 Bilinen Sorunlar

### Web & Backend ✅
- ✅ Tam işlevsel
- ✅ Gerçek zamanlı sohbet
- ⚠️ Duygu analiz tam çalışmıyor

### Mobil ⚠️ **BETA**
- ⚠️ Gradle build hataları
- ⚠️ Emülatörde kararsız
- ⚠️ APK oluşturulması zor
- ⚠️ **Tavsiye:** Expo kullanılması önerilir

---

## 🔐 Ortam Değişkenleri

**Backend:**
```json
{
  "ConnectionStrings": { "DefaultConnection": "Data Source=chat_app.db" },
  "AiService": { "Url": "https://huggingface.co/spaces/.../sentiment-analysis" }
}
```

**Frontend:**
```
REACT_APP_API_URL=https://chat-sentiment-api.onrender.com
```

---

## 🧪 Test

```bash
# Web
cd frontend && npm start

# Backend
cd backend && dotnet run

# AI - Hugging Face Spaces API sekmesinden test et
```

---


## 📚 Kaynaklar

- [React Docs](https://react.dev)
- [.NET Docs](https://docs.microsoft.com/dotnet)
- [Hugging Face](https://huggingface.co)
- [Vercel](https://vercel.com)
- [Render](https://render.com)

---

## Resimler
<img width="1815" height="807" alt="image" src="https://github.com/user-attachments/assets/93bc678b-5821-4429-9ab1-f0c4c33158fc" />
<img width="401" height="740" alt="image" src="https://github.com/user-attachments/assets/81667c36-67e3-4d4e-adec-34ca09902597" />
<img width="1815" height="890" alt="image" src="https://github.com/user-attachments/assets/cf01a72e-977a-4c56-88cb-dce527b11136" />





**Versiyon:** 1.0.0 | **Durum:** Beta | **Mobil:** Experimental ⚠️
