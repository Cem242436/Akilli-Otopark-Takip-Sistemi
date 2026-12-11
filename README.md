# 🚗⚡ Akıllı Otopark ve Elektrikli Araç Şarj Otomasyonu

Binek, SUV, Hibrit ve Tam Elektrikli araçların bir arada hizmet aldığı otopark ve şarj istasyonlarının tek merkezden yönetilmesini sağlayan **C# Windows Forms** ve **MySQL** tabanlı masaüstü otomasyon sistemidir.

---

## 📸 Uygulama Ekran Görüntüleri

### 1. Personel Girişi ve Dinamik Tarife Yönetimi
<img width="791" height="451" alt="Kullanıcı Girişi Formu" src="https://github.com/user-attachments/assets/b37f9081-45bc-4144-a1cb-7577df0cfd74" />
(pictures/Kullanici_Giriş_Formu.png)

### 2. Araç Girişi, Canlı Soket Haritası ve Ücret Hesaplama
(pictures/Arac_Kaydi_ve_Ucret_Hesaplama_Formu.png)

### 3. Araç Çıkışı ve İşlem Kayıtları
![Araç Çıkışı ve Kayıtlar](pictures/Arac_Cikisi_Formu.png)

---

## ✨ Temel Özellikler

* **Yetkili Personel Girişi:** Veritabanı doğrulamalı giriş sistemi ve işlem bazlı personel takibi.
* **Dinamik Tarife Güncelleme:** Araç tipine göre saatlik park ve şarj ücretlerinin arayüz üzerinden anlık güncellenmesi.
* **Akıllı Araç & Soket Kısıtlamaları:**
  * *Binek / SUV:* Şarj ve soket seçimi otomatik kilitlenir.
  * *Hibrit:* Yalnızca AC soket seçebilir, DC hızlı şarj engellenir.
  * *Elektrikli:* Hem AC (1.0x) hem DC hızlı şarj (1.50x) kullanabilir.
* **Canlı 14 Soket Haritası:** 7 AC + 7 DC soketin yeşil (**Boş**) ve kırmızı (**Dolu**) renk kodlarıyla anlık izlenmesi ve çift katmanlı doluluk koruması.
* **Fazla Şarj ve İşgal Kontrolü:** Batarya doluluğu `%100`'ü aştığında otomatik uyarı ve `+50 TL` işgal bedeli hesaplaması.

---

## 🛠️ Kullanılan Teknolojiler

* **Dil & Arayüz:** C# (.NET Windows Forms)
* **Veritabanı:** MySQL (`otoparksarjdb`)
* **Veri Erişimi:** `MySql.Data.MySqlClient` (Parametreli SQL sorguları)

---

## ⚙️ Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza indirin veya klonlayın:
   ```bash
   git clone (https://github.com/Cem242436/Akilli-Otopark-Takip-Sistemi.git)
