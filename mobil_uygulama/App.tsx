// Adım 1: Gerekli kütüphaneleri ve component'leri React Native'den import ediyoruz.
import React, { useState, useRef } from 'react';
import {
  SafeAreaView,
  View,
  Text,
  TextInput,
  TouchableOpacity,
  StyleSheet,
  FlatList,
  KeyboardAvoidingView,
  Platform,
  Alert,
} from 'react-native';
import axios from 'axios';

// Mesaj objemizin nasıl bir yapıda olacağını tanımlıyoruz.
interface Message {
  id: number | string;
  user: string;
  text: string;
  sentiment?: string;
}

// Ana uygulama component'imiz
const App = () => {
  // Web'deki ile aynı state'leri tanımlıyoruz.
  const [messages, setMessages] = useState<Message[]>([]);
  const [nickname, setNickname] = useState('');
  const [text, setText] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const flatListRef = useRef<FlatList>(null);

  const handleSendMessage = async () => {
    if (!text.trim() || !nickname.trim() || isLoading) return;

    setIsLoading(true);

    // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    // !!! DİKKAT: Render'daki backend'inizin URL'sini buraya yapıştırın! !!!
    // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    const API_URL = 'https://chat-app-wwhz.onrender.com/api/messages';

    const temporaryId = Date.now();
    const optimisticMessage: Message = {
      id: temporaryId,
      user: nickname,
      text,
      sentiment: 'analiz ediliyor...',
    };

    setMessages(prev => [...prev, optimisticMessage]);
    setText('');

    setTimeout(() => flatListRef.current?.scrollToEnd({ animated: true }), 100);

    try {
      const response = await axios.post(API_URL, {
        UserName: nickname,
        Content: text,
      });
      const analyzedMessage = response.data;
      setMessages(prev =>
        prev.map(msg =>
          msg.id === temporaryId ? { ...analyzedMessage, id: temporaryId } : msg
        )
      );
    } catch (error) {
      console.error("Mesaj gönderilemedi:", error);
      Alert.alert("Hata", "Mesaj gönderilirken bir sorun oluştu. API adresinizi kontrol edin veya internet bağlantınızı doğrulayın.");
      setMessages(prev => prev.filter(msg => msg.id !== temporaryId));
    } finally {
      setIsLoading(false);
    }
  };

  const renderMessage = ({ item }: { item: Message }) => {
    const isMyMessage = item.user === nickname;
    return (
      <View style={isMyMessage ? styles.sentContainer : styles.receivedContainer}>
        <View style={isMyMessage ? styles.sentBubble : styles.receivedBubble}>
          {!isMyMessage && <Text style={styles.user}>{item.user}</Text>}
          <Text style={isMyMessage ? styles.sentText : styles.receivedText}>{item.text}</Text>

          {item.sentiment && <Text style={styles.sentiment}>({item.sentiment})</Text>}
        </View>
      </View>
    );
  };

  return (
    <SafeAreaView style={styles.container}>
      <KeyboardAvoidingView
        behavior={Platform.OS === 'ios' ? 'padding' : 'height'}
        style={styles.keyboardAvoidingView} // DEĞİŞİKLİK: Inline style yerine StyleSheet'ten gelen stili kullandık.
      >
        <FlatList
          ref={flatListRef}
          data={messages}
          renderItem={renderMessage}
          keyExtractor={item => item.id.toString()}
          style={styles.messageList}
        />
        <View style={styles.inputContainer}>
          <TextInput
            style={styles.nicknameInput} // DEĞİŞİKLİK: Stilin adını daha anlaşılır yaptık.
            placeholder="Rumuz"
            value={nickname}
            onChangeText={setNickname}
            placeholderTextColor="#999"
          />
          <TextInput
            // DEĞİŞİKLİK: Inline stili kaldırıp, iki ayrı stili birleştirerek kullandık.
            style={[styles.input, styles.messageInput]}
            placeholder="Mesajınızı yazın..."
            value={text}
            onChangeText={setText}
            placeholderTextColor="#999"
          />
          <TouchableOpacity style={[styles.sendButton, isLoading && styles.disabledButton]} onPress={handleSendMessage} disabled={isLoading}>
            <Text style={styles.sendButtonText}>{isLoading ? '...' : 'Gönder'}</Text>
          </TouchableOpacity>
        </View>
      </KeyboardAvoidingView>
    </SafeAreaView>
  );
};

// DEĞİŞİKLİK: Tüm stilleri buraya taşıdık ve yeni stiller ekledik.
const styles = StyleSheet.create({
    container: { flex: 1, backgroundColor: '#f5f5f5' },
    keyboardAvoidingView: { flex: 1 }, // Yeni eklenen stil
    messageList: { flex: 1, paddingHorizontal: 10, paddingTop: 10 },
    inputContainer: { flexDirection: 'row', alignItems: 'center', padding: 10, borderTopWidth: 1, borderTopColor: '#ddd', backgroundColor: '#fff' },
    input: { borderWidth: 1, borderColor: '#ccc', borderRadius: 20, paddingHorizontal: 15, paddingVertical: 10, backgroundColor: '#fff' },
    nicknameInput: { borderWidth: 1, borderColor: '#ccc', borderRadius: 20, paddingHorizontal: 15, paddingVertical: 10, backgroundColor: '#fff' }, // `input` stilinin kopyası ama adı farklı.
    messageInput: { flex: 1, marginLeft: 10 }, // Yeni eklenen stil
    sendButton: { backgroundColor: '#007AFF', borderRadius: 20, padding: 12, marginLeft: 10 },
    disabledButton: { backgroundColor: '#9E9E9E' },
    sendButtonText: { color: 'white', fontWeight: 'bold' },
    sentContainer: { alignSelf: 'flex-end', marginVertical: 5 },
    receivedContainer: { alignSelf: 'flex-start', marginVertical: 5 },
    sentBubble: { backgroundColor: '#007AFF', borderRadius: 20, padding: 12, maxWidth: '80%' },
    receivedBubble: { backgroundColor: '#E5E5EA', borderRadius: 20, padding: 12, maxWidth: '80%' },
    sentText: { color: 'white', fontSize: 16 },
    receivedText: { color: 'black', fontSize: 16 },
    user: { fontSize: 12, fontWeight: 'bold', color: '#333', marginBottom: 4 },
    sentiment: { fontSize: 11, fontStyle: 'italic', color: '#666', marginTop: 4, alignSelf: 'flex-end' },
});

export default App;

