using HaberSitesi.Models;
using Microsoft.EntityFrameworkCore;

namespace HaberSitesi.Data
{
    public class HaberIslemleri
    {
        
        private readonly AppDbContext _context; 

        public HaberIslemleri(AppDbContext context)
        {
            _context = context;
        }
        
        public async Task<List<Haber>> GetHaberlerAsync()
        {
            var haberListesi = await _context.Haberler.ToListAsync();


            return haberListesi;
        }
        public async Task<Haber> GetHaberByIdAsync(int id)
        {
           var haberDetay = await _context.Haberler.FindAsync(id);
            
            return haberDetay;
        }

    }
}
