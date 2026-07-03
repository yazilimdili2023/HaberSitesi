using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HaberSitesi.Models
{
    public class Haber
    {
        [Key]
        public int HaberID { get; set; }

        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public DateTime YayinTarihi { get; set; } //= DateTime.Now;
        public int YazarID { get; set; }
        public int KategoriID { get; set; }
    }
}
