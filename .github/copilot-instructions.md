# ULUDOTT Sirk — Copilot Talimatları

Bu repository **Unity 6** ile geliştirilmiş bir oyun projesidir.
Oyun kodu `Assets/Scripts/` altında yer alır. Paket bağımlılıkları `Packages/` içindedir.
Proje, `com.marcoladatema.devtools` Editor araç paketini kullanır.

## Dil Kuralı

- C# içindeki **tüm isimler Türkçe** yazılır: sınıf, metot, alan, property, parametre, yerel değişken, namespace, enum, interface, delegate.
- **Klasör adları her zaman İngilizce** olur (`Scripts`, `Managers`, `Systems`, `UI`, `Scenes` vb.).
- `<summary>` yorumları ve `Debug.Log` mesajları **Türkçe** yazılır.
- Unity API adları (`MonoBehaviour`, `SerializeField`, `GameObject`, `Transform`...) ve üçüncü taraf isimleri **İngilizce kalır, dokunulmaz**.

## Kritik C# Kuralları

- `public` sınıf/metot/property için `<summary>` **zorunlu** — Türkçe, tek sorumluluk açıklar.
- `private` üyelere `<summary>` eklenmez.
- Sihirli sayılar kullanılmaz; adlandırılmış sabite (`SCREAMING_SNAKE_CASE`) dönüştürülür.
- Bir metot tek sorumluluk taşır. Kısaltma kullanılmaz.
- Dosya içi sıra: `using` → `namespace` → sınıf → `#region Sabitler` → `Ayarlar` → `Veri` → `Durum` → `Unity Lifecycle` → `Genel API` → `Dahili`.

Detaylı C# kuralları için `.github/instructions/csharp.instructions.md` dosyasına bakılır (`.cs` dosyaları düzenlenirken otomatik eklenir).
