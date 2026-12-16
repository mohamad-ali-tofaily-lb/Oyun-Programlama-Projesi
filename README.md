# Oyun Programlama Projesi

## 🎯 Oynanış (Gameplay)
Oyun bir **Birinci Şahıs Nişancı (FPS)** oyunudur. Haritanın rastgele belirlenen noktalarından düşmanlar doğar ve oyuncuyu bulmak için tamamen kendi yazdığımız yapay zeka tarafından yönetilirler. Oyuncunun amacı, üzerine gelen düşmanları vurarak hayatta kalmaktır. Oyun içerisinde düşmanlardan saklanabileceğiniz engeller, binalar ve kapılar bulunmaktadır.

### 🤖 Yapay Zeka Özellikleri (AI Features)
*   **Sıfırdan C# ile Yazılmış Sinir Ağı (Neural Network):** Düşmanlar, kural (if-else) tabanlı bir sistemle değil; tamamen kendi yazdığımız Sinir Ağı modelinin ağırlıklarına göre karar verirler.
*   **4 Farklı AI Aksiyonu:** Düşmanlar sinir ağı kararlarına göre; **Ateş Etme (Shoot)**, **Oyuncuyu Kovalamaca (Chase)**, **Yanlara Kaçma (Dodge)** ve **İyileşme (Heal)** aksiyonlarını uygular.
*   **Sınırlı İyileşme Gadget'ı:** Düşmanların sadece 3 adet iyileşme gadget'ı vardır. Yapay zeka, canı azaldığında bunu kullanmayı öğrenir.
*   **Keşif Mekanizması (Epsilon-Greedy):** Yapay zekanın sürekli aynı kararı vermesini engellemek için %15 oranında rastgele aksiyon deneme (Exploration) mekanizması eklenmiştir.
*   **Eğitilebilir Model (Untrained vs Pre-Trained):** Ana menüden "Eğitilmemiş (Untrained)" veya "Ön Eğitimli (Pre-Trained)" yapay zeka ile oyuna başlayabilirsiniz. Ön eğitimli model, ağırlıkları `Resources` klasöründeki JSON dosyasından yükler. Oyuncular kendi eğitimlerini kaydettiklerinde orijinal dosyayı ezmez, kendi bilgisayarlarına (`persistentDataPath`) kaydeder.

### ⚙️ Diğer Öne Çıkan Özellikler
*   **3D Ses ve Animasyonlar:** Düşmanların silah ve iyileşme sesleri mesafeye göre 3D (Spatial Audio) olarak duyulur. Animasyonlar Avatar Mask kullanılarak sorunsuz çalışır.
*   **Oyun İçi Menüler:** Sorunsuz çalışan Ana Menü (Untrained/Pre-Trained seçimi) ve Durdurma (Pause) Menüsü.
*   **Sürekli Entegrasyon (GitHub CI):** Proje, GitHub Actions (GameCI) kullanılarak her push işleminde otomatik test edilir ve derlenir.

## ⌨️ Kontroller (Controls)
*   **W, A, S, D:** Hareket Etme
*   **Fare (Mouse):** Etrafa Bakma
*   **Sol Tık (Left Click):** Ateş Etme
*   **Space (Boşluk):** Zıplama
*   **C:** Çömelme / Kalkma
*   **ESC:** Oyunu Durdurma (Pause) Menüsü


## 🔗 Bağlantılar (Links)
*   **🎥 Oynanış Videosu (2-5 Dakika):** https://youtu.be/yqWwWuoIOdg
*   **🕹️ Oynanabilir Oyun (Itch.io):** https://oyun-programlama-projesi.itch.io/oyun-programlama-projesi

YİĞİT BERAT KILIÇ - 24360859028
MOHAMAD ALI TOFAILY - 23360859810

---
*Bu proje Bursa Teknik Üniversitesi, Bilgisayar Mühendisliği BLM0364 Oyun Programlama dersi kapsamında geliştirilmiştir.*

