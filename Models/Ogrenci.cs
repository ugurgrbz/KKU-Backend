using System.ComponentModel.DataAnnotations;

namespace KampusApi.Models
{
    public class Ogrenci
    {
        [Key]
        public int Id { get; set; }
        public string OgrenciNo { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string TelefonNo { get; set; }
        public string Sifre { get; set; }

    }
}

