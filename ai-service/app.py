import gradio as gr
from transformers import pipeline
import os

# --- Model Yükleme ---
# Hugging Face'ten önceden eğitilmiş, Türkçe de anlayan bir duygu analizi modeli yüklüyoruz.
print("Duygu analizi modeli yükleniyor...")
try:
    # Model: cardiffnlp/twitter-xlm-roberta-base-sentiment
    sentiment_pipeline = pipeline(
        "sentiment-analysis", 
        model="cardiffnlp/twitter-xlm-roberta-base-sentiment"
    )
    print("Model başarıyla yüklendi.")
except Exception as e:
    # Modelin yüklenememesi kritik bir hatadır, bunu loglayalım.
    print(f"Model yüklenirken kritik bir hata oluştu: {e}")
    sentiment_pipeline = None

# --- Analiz Fonksiyonu ---
def analyze_sentiment(text):
    """
    Verilen metnin duygu analizini yapar ve sonucu Gradio'nun beklediği formatta döndürür.
    """
    # Modelin yüklenip yüklenmediğini kontrol et
    if sentiment_pipeline is None:
        return {"Hata": "Model yüklenemedi, lütfen Space loglarını kontrol edin."}
    
    # Gelen verinin geçerli bir metin olup olmadığını kontrol et
    if not isinstance(text, str) or not text.strip():
        return {"Hata": "Geçerli bir metin girilmedi."}
        
    try:
        # Pipeline'ı kullanarak analizi gerçekleştir
        results = sentiment_pipeline(text, return_all_scores=True)
        
        # Sonucu {'Pozitif': 0.9, 'Negatif': 0.05, 'Nötr': 0.05} formatına çevir
        confidences = {item['label']: item['score'] for item in results[0]}
        return confidences
    except Exception as e:
        print(f"Metin analizi sırasında bir hata oluştu: {e}")
        return {"Hata": str(e)}

# --- Gradio Arayüzü ve API Tanımı ---
# Gradio ile hem basit bir web arayüzü hem de bir API endpoint'i oluşturuyoruz.
demo = gr.Interface(
    fn=analyze_sentiment,
    inputs=gr.Textbox(placeholder="Analiz edilecek metni buraya yazın...", label="Metin"),
    outputs=gr.Label(num_top_classes=3, label="Duygu Analizi Sonucu"),
    title="Çok Dilli Duygu Analizi Servisi",
    description="Bu servis, girilen metnin Pozitif, Negatif veya Nötr olup olmadığını analiz eder. API endpoint'i aktiftir.",
    examples=[
        ["Bugün hava harika, çok mutluyum!"],
        ["Bu hizmetten hiç memnun kalmadım."],
        ["Toplantı yarın saat 10'da başlayacak."]
    ]
)

# --- Uygulamayı Başlatma ---
if __name__ == "__main__":
    # .queue() metodu: API istekleri için bir sıra oluşturarak uygulamayı daha stabil hale getirir ve API'yi aktif eder.
    # .launch() metodu: Uygulamayı başlatır. server_name="0.0.0.0" dış ağdan erişime izin verir.
    demo.queue().launch(server_name="0.0.0.0")
    