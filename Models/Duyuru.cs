using System.ComponentModel.DataAnnotations;

namespace KampusApi.Models
{
    public class Duyuru
    {
        [Key]
        public int Id { get; set; }

        public string Baslik { get; set; } = null!;

        public string Aciklama { get; set; } = null!;

        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}
