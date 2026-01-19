namespace KampusApi.Models
{
    public class Esya
    {
        public int Id { get; set; }

        // İlanı oluşturan (bulan kişi)
        public string OgrenciNo { get; set; }

        // Herkese açık alanlar
        public string EsyaAdi { get; set; }
        public string Aciklama { get; set; }
        public string Konum { get; set; }
        public DateTime Tarih { get; set; }
        public bool Kapandi { get; set; } = false;

        // 🔒 SADECE BULAN KİŞİNİN BİLDİĞİ ALANLAR
        public string? GizliAciklama { get; set; }
        public string? GizliFotoUrl { get; set; }
    }
}
