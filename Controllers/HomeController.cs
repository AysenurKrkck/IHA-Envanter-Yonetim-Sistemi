using IhaEnvanterSistemi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace IhaEnvanterSistemi.Controllers
{
    public class HomeController : Controller
    {
        private readonly IDroneRepository _droneRepository;
        private readonly IDroneTuruRepository _droneTuruRepository;

        // Constructor Injection ile Repository'leri içeri alıyoruz
        public HomeController(IDroneRepository droneRepository, IDroneTuruRepository droneTuruRepository)
        {
            _droneRepository = droneRepository;
            _droneTuruRepository = droneTuruRepository;
        }

        public IActionResult Index()
        {
            // Veritabanındaki tüm drone ve tür kayıtlarını Repository üzerinden çekiyoruz
            var tumDronelar = _droneRepository.GetAll(includeProps: "DroneTuru").ToList();
            var tumTurler = _droneTuruRepository.GetAll().ToList();

            // İstatistikleri ViewBag ile View sayfasına gönderiyoruz
            ViewBag.ToplamDrone = tumDronelar.Count;
            ViewBag.ToplamTur = tumTurler.Count;

            // En uzun uçuş süresine sahip İHA'yı LINQ ile buluyoruz (Kayıt yoksa "-" yazar)
            var enUzunUcus = tumDronelar.OrderByDescending(d => d.UcusSuresi).FirstOrDefault();
            ViewBag.EnUzunUcusModel = enUzunUcus != null ? $"{enUzunUcus.ModelAdi} ({enUzunUcus.UcusSuresi} dk)" : "Henüz kayıt yok";

            // En yüksek maliyetli İHA'yı LINQ ile buluyoruz
            var enPahaliDrone = tumDronelar.OrderByDescending(d => d.Fiyat).FirstOrDefault();
            ViewBag.EnPahaliModel = enPahaliDrone != null ? $"{enPahaliDrone.ModelAdi} ({enPahaliDrone.Fiyat:N0} ₺)" : "Henüz kayıt yok";

            // Son eklenen 3 dronu ana sayfada tablo olarak göstermek için Model olarak gönderiyoruz
            var sonEklenenler = tumDronelar.OrderByDescending(d => d.Id).Take(3).ToList();
            return View(sonEklenenler);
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