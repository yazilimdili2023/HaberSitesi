using System.Diagnostics;
using HaberSitesi.Data;
using HaberSitesi.Models;
using Microsoft.AspNetCore.Mvc;

namespace HaberSitesi.Controllers
{
    public class HomeController : Controller
    {
      
        private readonly AppDbContext _context;


        public HomeController(AppDbContext context)
        {
           _context = context;
        }

        public IActionResult Index()
        {
            var haberListem =_context.Haberler.ToList();


            return View(haberListem);
        }
        public IActionResult Yazarlar()
        { 
            var yazarListem = _context.Yazarlar.OrderByDescending(x => x.YazarID).ToList();

            return View(yazarListem);
        
        
        }
        [HttpPost]
        public IActionResult Yazarlar(Yazar yazarEkle)
        {
            
            if(ModelState.IsValid)
            { 
            yazarEkle.KayitTarihi = DateTime.Now;
           // yazarEkle.Email = "tewst@gmai.com";

            _context.Yazarlar.Add(yazarEkle);
            _context.SaveChanges();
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
