<img width="1010" height="966" alt="Kayıt 2026-06-19 120449" src="https://github.com/user-attachments/assets/643d7832-af56-42eb-8780-6ec5df48d09b" />

# Unity - Olay Güdümlü (Event-Driven) UI Mimari Yönetimi

Bu proje, Unity oyun motorunda arayüz elemanları (UI) ile oyun sistemleri (Ses, Oyun Mantığı vb.) arasındaki bağımlılığı sıfıra indiren (Decoupling) **Olay Güdümlü (Event-Driven) bir mimari prototiptir**. Projede tasarım deseni olarak **Observer (Gözlemci) Deseni** benimsenmiştir.

## 🛠️ Kullanılan Teknolojiler & Sürümler
* **Oyun Motoru:** Unity 2022.3 LTS
* **Programlama Dili:** C# (System.Action & Events)
* **Arayüz Sistemi:** TextMeshPro (TMP) & Unity UI Canvas

## 📐 Mimari Yaklaşım & Teknik Kazanımlar
* **Sıkı Sıkıya Bağlılığın Önlenmesi (Decoupling):** `UIManager` bileşeni, buton tetiklendiğinde hangi sesin çalacağını veya hangi karakterin yaratılacağını bilmez. Sadece statik `EventManager` kulesine bir sinyal (`OnGameStart`) fırlatır.
* **Modüler & Esnek Yapı (Observer Pattern):** `AudioManager` ve `GameManager` sınıfları, arayüzden tamamen bağımsız olarak bu sinyali arka planda dinler (`Subscribe`). Projeye yeni bir sistem (örn: Kamera Efektleri) eklenmek istendiğinde mevcut UI kodlarına dokunulmadan sadece yeni sınıf sinyale abone edilir.
* **Performans ve Bellek Yönetimi:** C# event yapılarında sıkça karşılaşılan bellek sızıntılarını (Memory Leak) önlemek amacıyla, tüm gözlemci sınıflarda `OnEnable` ile abonelik başlatılmış, `OnDisable` fonksiyonu ile sistem kapatıldığında abonelikten çıkış (`Unsubscribe`) işlemi güvenli bir şekilde gerçekleştirilmiştir.

## 🚀 Nasıl Çalışır?
1. Kullanıcı "Oyuna Başla" butonuna basar.
2. UI paneli kapanırken `EventManager.TriggerGameStart()` fonksiyonu tetiklenir.
3. Sinyali dinleyen Ses ve Oyun yöneticileri aynı anda (asenkron görünümlü modüler akışla) konsola başarı mesajlarını düşürür ve oyun içi metinleri günceller.
