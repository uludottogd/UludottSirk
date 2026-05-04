---
name: "C# MarcoLadatema Standartları"
description: "Tüm C# dosyalarında geçerli isimlendirme, bölümleme ve belgeleme kuralları"
applyTo: "**/*.cs"
---

# C# Kod Standartları — MarcoLadatema

## İsimlendirme

| Öğe                                          | Kural                  | Doğru                          | Yanlış              |
| -------------------------------------------- | ---------------------- | ------------------------------ | ------------------- |
| Sınıf / Struct / Enum / Interface / Delegate | `PascalCase`           | `OyuncuVerisi`, `IHareket`     | `oyuncuVerisi`      |
| Public metot / property                      | `PascalCase`           | `HavuzdanAl()`, `AktifMi`      | `havuzdanAl()`      |
| Private / protected / internal alan          | `_camelCase`           | `_hız`, `_canPuanı`            | `hız`, `CanPuanı`   |
| Parametre / yerel değişken                   | `camelCase`            | `hedefKonum`, `nesneIndex`     | `_hedefKonum`       |
| `const` / `static readonly`                  | `SCREAMING_SNAKE_CASE` | `MAKS_HIZ`, `KRITIK_CAN_ESIGI` | `MaksHız`           |
| Namespace                                    | `PascalCase`           | `ProjeAdı.Managers`            | `projeAdı.managers` |

Türkçe karakterler (ş, ğ, ü, ö, ı, ç, İ) isimlerde kullanılır ve doğrudur.

## Dosya İçi Zorunlu Sıralama

```csharp
using System;             // System önce
using UnityEngine;        // Unity sonra
// Harici kütüphaneler en sonda

namespace ProjeAdı.Managers
{
    /// <summary> Sınıfın tek cümlelik sorumluluğu. </summary>
    public class DüşmanYöneticisi : MonoBehaviour
    {
        #region Sabitler      // const, static readonly
        #region Ayarlar       // [SerializeField] alanlar
        #region Veri          // private alanlar
        #region Durum         // property'ler
        #region Unity Lifecycle  // Awake, Start, OnEnable, OnDisable, Update...
        #region Genel API     // public metotlar
        #region Dahili        // private metotlar
    }
}
```

Sadece var olan gruplar için region açılır — her sınıfın tüm bölümlere sahip olması gerekmez.

## #region Kuralları

**Zorunlu kullanım:**

- Sınıf ≥ 3 farklı üye kategorisi içeriyorsa region **zorunludur**
- Unity MonoBehaviour lifecycle metotları için `#region Unity Lifecycle` **her zaman zorunludur**

**Yasak kullanım:**

- Küçük, tek amaçlı sınıflarda region eklenmez
- Kod gizlemek veya uzunluğu saklamak için region kullanılmaz
- Sınıf fazla büyüdüyse region değil, sınıf bölünür

**İzin verilen etiketler (yalnızca Türkçe):**
`Sabitler`, `Ayarlar`, `Bileşenler`, `Veri`, `Durum`, `Unity Lifecycle`, `Genel API`, `Dahili`, `Execute`
İngilizce etiket kullanılmaz.

## `<summary>` Kuralları

```csharp
// DOĞRU — public üye, Türkçe, sorumluluk odaklı
/// <summary> Havuzdan pasif bir nesne döndürür. Yoksa yeni instantiate eder. </summary>
public T HavuzdanAl() { ... }

// DOĞRU — public sınıf
/// <summary> Düşman pozisyonlarını takip eden ve hedefe yönlendiren yönetici. </summary>
public class DüşmanYöneticisi : MonoBehaviour { ... }

// DOĞRU — private, açıklama gerektiren yer, tek satır yorum yeterli
// 0=Pzt, 1=Sal, 2=Çar, 3=Per, 4=Cum, 5=Cmt
private int _günIndex;

// YANLIŞ — private üyeye <summary> eklendi
/// <summary>Günün indexi.</summary>  ← EKLEME
private int _günIndex;

// YANLIŞ — İngilizce summary
/// <summary>Returns an object from the pool.</summary>  ← EKLEME
public T HavuzdanAl() { ... }
```

`<param>` etiketi: Parametrenin adı ve türü açıklamaya yetmiyorsa eklenir, değilse eklenmez.

## Kod Kalitesi

```csharp
// YANLIŞ — sihirli sayı
if (can < 20) BaşarısızOl();

// DOĞRU — adlandırılmış sabit
private const int KRITIK_CAN_ESIGI = 20;
if (can < KRITIK_CAN_ESIGI) BaşarısızOl();

// YANLIŞ — kısaltma
private int _n;
private void Hesapla() { }

// DOĞRU — açık isim
private int _aktifDüşmanSayısı;
private void HedefKonumuHesapla() { }
```

Bir metot tek sorumluluk taşır. Metot adı değiştirilmeden ne yaptığı tam anlatılamıyorsa bölünmesi gerekir.
