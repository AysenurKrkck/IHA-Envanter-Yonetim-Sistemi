using IhaEnvanterSistemi.Models;
using Microsoft.AspNetCore.Mvc;

namespace IhaEnvanterSistemi.Controllers
{
    public class DroneTuruController : Controller
    {
        private readonly IDroneTuruRepository _droneTuruRepository;
        private readonly IDroneRepository _droneRepository;

        public DroneTuruController(IDroneTuruRepository droneTuruRepository, IDroneRepository droneRepository)
        {
            _droneTuruRepository = droneTuruRepository;
            _droneRepository = droneRepository;
        }

        public IActionResult Index()
        {
            List<DroneTuru> objDroneTuruList = _droneTuruRepository.GetAll().ToList();
            return View(objDroneTuruList);
        }

        public IActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(DroneTuru droneTuru)
        {
            if (ModelState.IsValid)
            {
                _droneTuruRepository.Ekle(droneTuru);
                _droneTuruRepository.Kaydet();
                TempData["basarili"] = "Yeni Drone Türü başarıyla oluşturuldu!";
                return RedirectToAction("Index");
            }
            return View();
        }

        public IActionResult Guncelle(int? id)
        {
            if (id == null || id == 0) return NotFound();
            DroneTuru? droneTuruVt = _droneTuruRepository.Get(u => u.Id == id);
            if (droneTuruVt == null) return NotFound();
            return View(droneTuruVt);
        }

        [HttpPost]
        public IActionResult Guncelle(DroneTuru droneTuru)
        {
            if (ModelState.IsValid)
            {
                _droneTuruRepository.Guncelle(droneTuru);
                _droneTuruRepository.Kaydet();
                TempData["basarili"] = "Drone Türü başarıyla güncellendi!";
                return RedirectToAction("Index");
            }
            return View();
        }

        public IActionResult Sil(int? id)
        {
            if (id == null || id == 0) return NotFound();
            DroneTuru? droneTuruVt = _droneTuruRepository.Get(u => u.Id == id);
            if (droneTuruVt == null) return NotFound();
            return View(droneTuruVt);
        }

        // SİLME (POST - Bağlı Drone Kontrolü Dahil)
        [HttpPost, ActionName("Sil")]
        public IActionResult SilPOST(int? id)
        {
            DroneTuru? droneTuru = _droneTuruRepository.Get(u => u.Id == id);
            if (droneTuru == null)
            {
                return NotFound();
            }

            // Bu türe bağlı kayıtlı bir drone var mı diye LINQ Any() ile kontrol ediyoruz
            bool bagliDroneVarMi = _droneRepository.GetAll().Any(d => d.DroneTuruId == id);
            if (bagliDroneVarMi)
            {
                TempData["hata"] = $"'{droneTuru.Ad}' türüne bağlı kayıtlı İHA'lar bulunduğu için bu tür silinemez! Önce ilgili İHA'ları silin veya türünü değiştirin.";
                return RedirectToAction("Index");
            }

            _droneTuruRepository.Sil(droneTuru);
            _droneTuruRepository.Kaydet();
            TempData["basarili"] = "Drone Türü başarıyla silindi!";
            return RedirectToAction("Index");
        }
    }
}