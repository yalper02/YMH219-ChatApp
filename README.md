# YMH219-ChatApp (TCP/IP Sohbet Uygulaması)

Nesne Tabanlı Programlama (YMH219) dersi kapsamında geliştirilen, **C# WinForms** ve **TCP/IP (`TcpListener` / `TcpClient`)** tabanlı asenkron sohbet uygulaması.

## Özellikler
- **Asenkron Ağ İletişimi:** `async/await` ve `NetworkStream` / `StreamReader` / `StreamWriter` ile bloklamayan istemci-sunucu haberleşmesi.
- **Özel Mesaj Protokolü:** `TYPE|HH:mm:ss|SENDER|CONTENT` satır tabanlı tel formatı (`Join`, `Leave`, `Normal`, `System`).
- **UI Thread Güvenliği:** Arka plan ağ olaylarında form kontrollerini güvenli güncellemek için `InvokeRequired` tabanlı `SafeUiUpdate` yapısı.
- **Bağlı İstemci Takibi:** Sunucu tarafında bağlanan istemcilerin kullanıcı adı, uç nokta (`IP:Port`) ve bağlantı zamanı bilgileriyle listelenmesi.
- **Hata Yönetimi:** Bağlantı hatalarında veya sunucu kapalıyken yapılan denemelerde uygulamanın kapanmadan kullanıcıyı bilgilendirmesi.

## Proje Yapısı
- `ChatMessage.cs`: Mesaj modeli (`ChatMessageType`, `Sender`, `Content`, `Timestamp`), serileştirme/ayrıştırma (`ToWireFormat`, `FromWireFormat`) ve biçimlendirme (`ToString`).
- `ChatServer.cs`: `TcpListener` ile gelen bağlantıları kabul eden, istemci oturumlarını yöneten ve mesajları bağlı istemcilere yayınlayan (`BroadcastAsync`) sunucu servisi.
- `ChatClient.cs`: Sunucuya bağlanan, mesaj gönderen ve sunucudan gelen paketleri dinleyen istemci servisi.
- `Form1.cs` & `Form1.Designer.cs`: Sunucu kontrolü, bağlantı ayarları, bağlı istemci listesi ve mesajlaşma arayüzü.

## Çalıştırma ve Test
1. Çözümü Visual Studio'da açın ve derleyin (`Ctrl + Shift + B`).
2. Uygulamayı çalıştırın, port (varsayılan `5000`) bilgisini girip **Sunucu Başlat** butonuna basın.
3. Kullanıcı adını girip (`127.0.0.1:5000`) **Bağlan** seçeneğiyle sohbete katılın.
4. İkinci bir istemciyle test etmek için derlenen `.exe` dosyasını (`bin\Debug\...`) ikinci kez çalıştırıp farklı bir kullanıcı adıyla bağlanın ve mesaj gönderin.

## Ekran Görüntüleri
![Sunucu ve Bağlantı](screenshots/01-sunucu-ve-baglanti.png)
![Mesajlaşma ve Bağlı İstemciler](screenshots/02-mesajlasma-ve-istemciler.png)

## Öğrenci Bilgileri
* **Ad Soyad:** Yiğit Alper Ayhan
* **Öğrenci Numarası:** 250542014