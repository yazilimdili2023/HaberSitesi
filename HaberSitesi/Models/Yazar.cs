using System.ComponentModel.DataAnnotations;

namespace HaberSitesi.Models
{
    public class Yazar
    {
        [Key]
        public int YazarID { get; set; }
        public string AdSoyad { get; set; }
        public string? Email { get; set; }
        public DateTime KayitTarihi { get; set; } ///= DateTime.Now;
        //public ICollection<Haber> Haberler { get; set; } = new List<Haber>();
    }
}
