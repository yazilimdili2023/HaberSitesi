using System.ComponentModel.DataAnnotations;

namespace HaberSitesi.Models
{
    public class Kategori
    {
        [Key]
        public int KategoriID { get; set; }
        public string KategoriAdi { get; set; }

    }
}
