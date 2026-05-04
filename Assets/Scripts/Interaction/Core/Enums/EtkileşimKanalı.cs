namespace Sirk.Etkileşim
{
    /// <summary> Etkileşim kanallarını tanımlar. </summary>
    /// <remarks> Kanallar fiziksel tuşu değil bir eylemin anlamını temsil ederler. Tuş atamaları AyarlarYöneticisi üzerinden runtime'da değiştirilebilir. </remarks>
    public enum EtkileşimKanalı
    {
        BirincilEylem,
        İkincilEylem,
        ÜçüncülEylem,
        DördüncülEylem,
        BeşincilEylem,
        AltıncılEylem,

        KaydırmaYukarı,
        KaydırmaAşağı,

        Al,
        Bırak,
        Fırlat,
        Yerleştir,
        İncele,

        HızlıKullan,
        EnvanterAç,
        EnvanterKapat,

        HotbarSlot1,
        HotbarSlot2,
        HotbarSlot3,
        HotbarSlot4,
        HotbarSlot5,
        HotbarSlot6,
        HotbarSlot7,
        HotbarSlot8,
        HotbarSlot9,

        DiyalogBaşlat,
        Diyalogİlerlet,
        DiyalogAtla,
        SeçenekBirincil,
        Seçenekİkincil,
        SeçenekÜçüncül,
        SeçenekDördüncül,
        DiyalogBitir,

        Onayla,
        Reddet,
        İptal,

        MenüAç,
        MenüKapat,
        Önceki,
        Sonraki
    }
}
