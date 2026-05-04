# 02 — Mekanikler

## Ana Mekanikler (Özet)

1. Konuşma (Diyalog Sistemi)
2. Not Defteri
3. Kamera Kullanımı
4. Albüm
5. Oyuncu Odası (Kırmızı Oda / Mantar Pano)

---

## 1. Konuşma Eylemi (Diyalog Sistemi)

### Başlatma Yöntemleri
- **Yöntem 1:** Oyuncu NPC'ye yaklaşır, etkileşim mesafesine girince etkileşim tuşuna basar.
- **Yöntem 2:** Senaryo gereği NPC'nin konuşmayı bizzat başlattığı sahneler.

### Diyalog Akışı
- NPC önce kendi diyalog metnini söyler.
- Ardından oyuncu mevcut yanıt seçeneklerinden birini seçer.
- Oyuncunun diyalogdan önce topladığı bilgiler veya objeler, mini oyunlar aracılığıyla yeni diyalog seçeneklerinin kilidini açabilir.

### Arayüz
- Konuşmalar 2D bir arayüzde gerçekleşir: NPC sanat eseri (portre) + arka plan görselinden oluşur.
- Sabit NPC'lerde arka plan sabittir.
- Hareket eden (bölge gezen) NPC'lerde arka plan, NPC'nin o anki konumuna göre dinamik olarak değişir.

### Not Defteri Entegrasyonu
- Oyuncu diyalog sırasında istediği zaman not defterini açabilir ve topladığı bilgilere başvurabilir.

---

## 2. Not Defteri

### Genel İşlev
Not defteri, oyuncunun topladığı tüm önemli bilgileri otomatik olarak kaydeden bir bilgi yönetim sistemidir. Oyuncu istediği zaman not defteri butonuyla bu arayüzü açabilir.

### Bilgi Kaynakları (Otomatik Kayıt)
- Diyaloglar sırasında duyulan önemli cümleler
- Keşif sırasında duyulan çevresel ses ipuçları
- Çevreden toplanan objeler/eşyalar
- Karşılaşılan olaylar
- Oyuncunun çektiği fotoğraflardan yapılan analizlerin sonuçları

### Not Defteri Entegrasyonu — Diyalog Kilidi Açma
Kaydedilen bilgiler, NPC konuşma paragraflarıyla birleştirilerek daha önce kilitli olan diyalog seçeneklerini açabilir.

### Örnek Girdiler
```
[Fotoğraf] — "Bu fotoğrafın arka planında bir adam var"
[Eşya]     — "Eski, paslı bir anahtar"
[Eşya]     — "Sağlam görünümlü bir levye"
[Not]      — "Muhtar beni arka odaya sokmadı"
[Not]      — "Muhtar: 'Sirkimiz 3 gün sonra gösterisini yapacak'"
```

---

## 3. Kamera Mekaniği

### Genel İşlev
Oyuncu, elindeki kamera cihazıyla fotoğraf çekebilir. Kamera 1960–70'ler dönemine ait vintage bir film kamerasıdır (Nikon veya Canon modeli referans olarak kullanılmaktadır).

### Fotoğraf Kuralları
- Yalnızca oyun açısından anlamlı olan belirli kareler fotoğraf çekince kullanılabilir bilgiye dönüşür.
- Bazı görevler, ilerlemenin devam edebilmesi için tüm belirtilen karelerin çekilmiş olmasını zorunlu kılar (ilerleme kilidi).

### İşleme Akışı
```
Fotoğraf Çek → Kırmızı Oda'da İşle → Menüden Her Zaman Erişilebilir
```

---

## 4. Albüm Mekaniği

### Genel İşlev
Albüm iki paralel sistemi bir arada barındırır:

**Sistem 1 — Konuşma Arşivi:**
- Oyuncunun gerçekleştirdiği tüm diyaloglar kaydedilir.
- Not defteri menüsünden geçmiş konuşmalar tekrar görüntülenebilir.

**Sistem 2 — Fotoğraf Albümü:**
- Oyuncunun çektiği fotoğraflar kırmızı odada işlendikten sonra albüme eklenir.
- Albüm her zaman erişilebilir durumdadır.

---

## 5. Oyuncu Odası / Kırmızı Oda / Mantar Pano

### Oyuncu Odası
- Ana karakterin her günün sonunda döndüğü kişisel odası.
- İçinde Kırmızı Oda ve Mantar Pano bulunur.

### Kırmızı Oda
- Fotoğrafların banyo edildiği/işlendiği karanlık oda.
- Çekilen fotoğraflar ancak burada işlendikten sonra görünür hale gelir.
- İşlenen önemli fotoğraflar otomatik olarak Mantar Pano'ya aktarılır.

### Mantar Pano
- İşlenmiş önemli fotoğraflar burada görüntülenir.
- Ek önemli bilgiler yapışkanlı notlar olarak panoya eklenir.
- **Mini Oyun Mekaniği:** Oyuncu fotoğrafları ve bilgileri birleştirerek yararlı yeni bilgiler üretir. Üretilen bilgiler otomatik olarak not defterine kaydedilir.

---

## 6. Gece-Gündüz Sistemi

### Geçiş Kuralları
- **Gündüz → Akşam/Gece:** Oyuncu o günkü tüm konuşmalarını tamamladığında geçiş gerçekleşir.
- **Gece → Ertesi Gün:** Oyuncu o geceye ait tüm görevleri tamamladığında geçiş gerçekleşir.

### Ek Not
- Gece-gündüz döngüsünde belirli alanlara erişmek için birden fazla yol bulunmalıdır.

---

## 7. Ara Sahneler (Cutscene)

- Ara sahneler belirli kodlanmış olaylarda tetiklenir.
- Her ara sahne **2–3 kareden** oluşur.
- Örnek 1: Sirk gösterisi provası sahnesi.
- Örnek 2: Bir NPC, oyuncunun izinsiz girdiği kısıtlı alana kızgın bir şekilde girer.

---

## 8. Kayıt Sistemi

- Her bölümün/kısımın başında ve sonunda otomatik kayıt noktası oluşturulur.
- Oyuncu yalnızca bu otomatik kayıt noktalarından yükleme yapabilir.
- Oyuncu istediği zaman "Kaydet ve Çık" seçeneğini kullanabilir.
- "Devam Et" seçeneği oyuncuyu kaldığı yerden sürdürür.

---

## 9. Görev Sistemi

- Oyuncunun gün içinde ve gece yapması gereken görevler not defterinde listelenir.
- Görevler sabah uyandığında ve olaylar geliştikçe güncellenir.

---

## 10. Şiddet İçeriği Tasarım Kararı

**Soru:** Kan ve şiddet içeren sahnelerde bulanık piksel efekti kullanılsın mı?

**Karar:** Evet. Kült ritüellerine ait korku sahnelerinde piksel sansürü uygulanacak. Bu yaklaşım:
- Oyunun "tatlı/neşeli" başlangıçtan giderek kararan atmosfer yolculuğuyla tutarlılık sağlar.
- Gerçekçi grafiklere başvurmadan stilize görünümü korur.
- Korku ve merak hissini oyuncunun hayal gücüne bırakır.
- İmmersiyon kırılmasını önler.

---

## Trello — Mekanikler Listesi (Görev Kartları)

| Kart Adı | Liste |
|---|---|
| First Person kamera | Mekanikler |
| Yürüme | Mekanikler |
| Eğilme | Mekanikler |
| Kamera ile fotoğraf çekme | Mekanikler |
| Çekilen fotoğrafların kaydedilmesi | Mekanikler |
| Diyalog sistemi | Mekanikler |
| Not Defteri | Mekanikler |
| Fotoğrafların not defterine kayıt edilmesi | Mekanikler |
| Diyalogların not defterine kayıt edilmesi | Mekanikler |
| Kırmızı odada panoyu inceleme | Mekanikler |
| Görev Sistemi | Mekanikler |
| Gündüz-Akşam-Gece arasında geçiş | Mekanikler |
