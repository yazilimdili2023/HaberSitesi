using System.Diagnostics;
using HaberSitesi.Data;
using HaberSitesi.Models;
using Microsoft.AspNetCore.Mvc;

namespace HaberSitesi.Controllers
{
    public class HomeController : Controller
    {
      
        //private readonly AppDbContext _context;
        private readonly HaberIslemleri _haberIslemleri;

        public HomeController( HaberIslemleri haberIslemleri)
        {
            
            _haberIslemleri = haberIslemleri;
        }

        public IActionResult Index()
        {
            var haberListem =_haberIslemleri.GetHaberlerAsync();


            return View(haberListem);
        }
        public IActionResult Details(int id)
        {
            var haberdetay = _haberIslemleri.GetHaberByIdAsync(id);
            //ViewBag.Baslik = haberdetay.Baslik;
            // ViewBag.haberid = id;
            return View(haberdetay);
        
        }
        public IActionResult Sil(int id)
        {
            //var haberdetay = _context.Haberler.FirstOrDefault(x => x.HaberID == id);
            //var silinenhaber= _context.Haberler.SingleOrDefault(x => x.HaberID == id);
            //var silinenhaberid = _context.Haberler.First();
            //ViewBag.Baslik = haberdetay.Baslik;
            // ViewBag.haberid = id;

            //_context.Yazarlar.Add(yazarEkle);
            //_context.SaveChanges();
            //var gelenid= _context.Haberler.Find(id);
            //if (gelenid!=null)
            //{
            //    _context.Haberler.Remove(gelenid);
            //_context.SaveChanges();
            //}

           



            return RedirectToAction("Index");

        }
        public IActionResult Yazarlar()
        { 
            //var yazarListem = _context.Yazarlar.OrderByDescending(x => x.YazarID).ToList();

            return View();
        
        
        }
        [HttpPost]
        public IActionResult Yazarlar(Yazar yazarEkle)
        {
            
            if(ModelState.IsValid)
            { 
            yazarEkle.KayitTarihi = DateTime.Now;
            yazarEkle.Email = "tewst@gmai.com";

          //  _context.Yazarlar.Add(yazarEkle);
          //  _context.SaveChanges();
                return RedirectToAction("Yazarlar");
            }
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
