# Altyapı Yol Haritası

Sistemler katmanlı inşa edilir. Her katman bir üsttekine bağımlı olduğundan aşağıdan yukarı ilerlenir.

---

## Katman 1 — Yönetici Altyapısı

Diğer tüm sistemler bu katmana bağımlıdır.

| Sistem                 | Açıklama                                                                                                        | Durum |
| ---------------------- | --------------------------------------------------------------------------------------------------------------- | ----- |
| `OyunDurumuYöneticisi` | Oyunun anlık durumu: Oynanıyor, Duraklatıldı, Diyalog, Envanter, AraSahne. Input haritası buradan değiştirilir. | [X]   |
| `AyarlarYöneticisi`    | Fare hassasiyeti, ses seviyesi, grafik ayarları. Veriler KayıtYöneticisi aracılığıyla JSON formatında saklanır. | [X]   |
| `SahneYöneticisi`      | Sahne yükleme, geçiş efektleri, yükleme ekranı.                                                                 | [X]   |
| `SesYöneticisi`        | Müzik ve efekt kanalları, fade in/out, ses havuzu.                                                              | [X]   |

---

## Katman 2 — Oyuncu Altyapısı

Katman 1 tamamlandıktan sonra oyuncu sistemleri genişletilir.

| Sistem                | Açıklama                                                                       | Durum |
| --------------------- | ------------------------------------------------------------------------------ | ----- |
| `OyuncuDurumMakinesi` | Normal, Kovalanıyor, Saklanıyor, Diyalogda gibi durumlar.                      | [X]   |
| `EtkileşimSistemi`    | Raycast tabanlı, önündeki etkileşilebilir nesneyi algılar, UI prompt tetikler. | [X]   |
| `EnvanterSistemi`     | slot, eşya ekleme / çıkarma / kullanma.                                        |       |

---

## Katman 3 — Oyun Dünyası Altyapısı

Oyuncu altyapısı hazır olduktan sonra dünya nesneleri yazılır.

| Sistem                  | Açıklama                                                      | Durum |
| ----------------------- | ------------------------------------------------------------- | ----- |
| `EtkileşilebilirTabanı` | Tüm etkileşilebilir nesnelerin türeyeceği soyut taban sınıfı. | [X]   |
| `DiyalogSistemi`        | Konuşma verisi, satır satır ilerleme, NPC entegrasyonu.       |       |
| `GündüzGeceDöngüsü`     | Zaman takibi, gündüz/gece geçiş tetikleyicileri.              |       |

---

## Katman 4 — Oyun Mekaniği

Altyapı tamamlandıktan sonra oyuna özgü mekanikler yazılır.

| Sistem              | Açıklama                                                   | Durum |
| ------------------- | ---------------------------------------------------------- | ----- |
| `FotoğrafMekaniği`  | Çekme, fotoğraf verisi kaydetme, mantar panosuna bağlantı. |       |
| `ManturPanosu`      | Fotoğrafları yerleştirme, ipucu tetikleme.                 |       |
| `DüşmanYapayZekası` | Devriye, kovalama, ses/görüş algısı.                       |       |

---

## Geliştirici Araçları Paketi — Gelecek Görevler

| Görev    | Runtime Inspector Penceresi                                                                                                                          |
| -------- | ---------------------------------------------------------------------------------------------------------------------------------------------------- |
| Açıklama | Runtime değerlerini izlemek için Custom Editor penceresi. Kişisel geliştirici araçları paketine yazılacak, ihtiyaç duyulan projelere dahil edilecek. |
