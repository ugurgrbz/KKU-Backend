using System.ComponentModel.DataAnnotations;

namespace KampusApi.Models
{
    public class Talep
    {
        [Key]
        public int Id { get; set; }

        // Hangi eşyaya talep atıldı
        public int EsyaId { get; set; }

        // Talebi atan kişi
        public string TalepEdenOgrenciNo { get; set; }

        // Sahip olduğunu kanıtlayan açıklama
        public string TalepAciklama { get; set; }

        // Opsiyonel foto (şimdilik string)
        public string? TalepFotoUrl { get; set; }

        // Beklemede / Kabul / Reddedildi
        public TalepDurumu Durum { get; set; } = TalepDurumu.Beklemede;

        public Esya? Esya { get; set; }

        public DateTime Tarih { get; set; }

    }
}
