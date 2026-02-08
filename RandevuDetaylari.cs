namespace Ortak_Paylasilan
{
    public class RandevuDetaylari
    {
        // Randevu Anahtarı (Silme/Güncelleme için gereklidir)
        public int RandevuID { get; set; }
        public DateTime Tarih { get; set; }

        // Müşteri Bilgileri (Musteriler tablosundan çekildi)
        public string MusteriAd { get; set; }
        public string MusteriSoyad { get; set; }
        public string TelefonNo { get; set; }

        // Hizmet Bilgileri (Hizmetler tablosundan çekildi)
        public string HizmetAd { get; set; }
        public decimal Ucret { get; set; }
        public int Sure { get; set; } // Hizmetler modelinize uygun olarak int

        // Silme işlemini HizmetID üzerinden yapıyorsanız:
        public int HizmetID { get; set; }
    }
}
