using IhaEnvanterSistemi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IhaEnvanterSistemi.Controllers
{
    public class DroneController : Controller
    {
        private readonly IDroneRepository _droneRepository;
        private readonly IDroneTuruRepository _droneTuruRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public DroneController(
            IDroneRepository droneRepository,
            IDroneTuruRepository droneTuruRepository,
            IWebHostEnvironment webHostEnvironment)
        {
            _droneRepository = droneRepository;
            _droneTuruRepository = droneTuruRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        // LİSTELEME + ARAMA VE ÇİFT KRİTERLİ FİLTRELEME
        public IActionResult Index(string? aramaKelimesi, int? turId, string? shgmSinifi)
        {
            var sorgu = _droneRepository.GetAll(includeProps: "DroneTuru");

            // 1. Model adı veya üreticiye göre metin araması
            if (!string.IsNullOrWhiteSpace(aramaKelimesi))
            {
                sorgu = sorgu.Where(d =>
                    (d.ModelAdi != null && d.ModelAdi.Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase)) ||
                    (d.Uretici != null && d.Uretici.Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase)));
            }

            // 2. Görev / Platform Türüne göre filtreleme
            if (turId.HasValue && turId.Value > 0)
            {
                sorgu = sorgu.Where(d => d.DroneTuruId == turId.Value);
            }

            // 3. SHGM Sınıfına göre filtreleme (İHA-0, İHA-1, İHA-2, İHA-3)
            if (!string.IsNullOrWhiteSpace(shgmSinifi))
            {
                sorgu = sorgu.Where(d => d.ShgmSinifi == shgmSinifi);
            }

            ViewBag.DroneTuruList = _droneTuruRepository.GetAll()
                .Select(k => new SelectListItem
                {
                    Text = k.Ad,
                    Value = k.Id.ToString(),
                    Selected = (turId.HasValue && k.Id == turId.Value)
                });

            ViewBag.ShgmSinifList = new List<SelectListItem>
            {
                new SelectListItem { Text = "İHA-0", Value = "İHA-0", Selected = shgmSinifi == "İHA-0" },
                new SelectListItem { Text = "İHA-1", Value = "İHA-1", Selected = shgmSinifi == "İHA-1" },
                new SelectListItem { Text = "İHA-2", Value = "İHA-2", Selected = shgmSinifi == "İHA-2" },
                new SelectListItem { Text = "İHA-3", Value = "İHA-3", Selected = shgmSinifi == "İHA-3" }
            };

            ViewBag.AramaKelimesi = aramaKelimesi;

            return View(sorgu.ToList());
        }

        // EKLEME (GET)
        public IActionResult Ekle()
        {
            ViewBag.DroneTuruList = _droneTuruRepository.GetAll()
                .Select(k => new SelectListItem
                {
                    Text = k.Ad,
                    Value = k.Id.ToString()
                });
            return View();
        }

        // EKLEME (POST - Resim Yükleme Dahil)
        [HttpPost]
        public IActionResult Ekle(Drone drone, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;

                if (file != null)
                {
                    // Çakışmayı önlemek için Guid ile benzersiz dosya adı üretiyoruz
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    string dronePath = Path.Combine(wwwRootPath, @"images");

                    using (var fileStream = new FileStream(Path.Combine(dronePath, fileName), FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }

                    drone.ResimUrl = @"\images\" + fileName;
                }

                _droneRepository.Ekle(drone);
                _droneRepository.Kaydet();
                TempData["basarili"] = "Yeni Drone envantere başarıyla eklendi!";
                return RedirectToAction("Index");
            }

            ViewBag.DroneTuruList = _droneTuruRepository.GetAll()
                .Select(k => new SelectListItem
                {
                    Text = k.Ad,
                    Value = k.Id.ToString()
                });
            return View();
        }

        // GÜNCELLEME (GET)
        public IActionResult Guncelle(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Drone? droneVt = _droneRepository.Get(u => u.Id == id);
            if (droneVt == null)
            {
                return NotFound();
            }

            ViewBag.DroneTuruList = _droneTuruRepository.GetAll()
                .Select(k => new SelectListItem
                {
                    Text = k.Ad,
                    Value = k.Id.ToString()
                });
            return View(droneVt);
        }

        // GÜNCELLEME (POST - Yeni resim seçilirse eskisini silip yenisini kaydeder)
        [HttpPost]
        public IActionResult Guncelle(Drone drone, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;

                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    string dronePath = Path.Combine(wwwRootPath, @"images");

                    // Eski resim varsa sunucudan temizle
                    if (!string.IsNullOrEmpty(drone.ResimUrl))
                    {
                        var eskiResimYolu = Path.Combine(wwwRootPath, drone.ResimUrl.TrimStart('\\'));
                        if (System.IO.File.Exists(eskiResimYolu))
                        {
                            System.IO.File.Delete(eskiResimYolu);
                        }
                    }

                    using (var fileStream = new FileStream(Path.Combine(dronePath, fileName), FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }

                    drone.ResimUrl = @"\images\" + fileName;
                }

                _droneRepository.Guncelle(drone);
                _droneRepository.Kaydet();
                TempData["basarili"] = "Drone bilgileri başarıyla güncellendi!";
                return RedirectToAction("Index");
            }

            ViewBag.DroneTuruList = _droneTuruRepository.GetAll()
                .Select(k => new SelectListItem
                {
                    Text = k.Ad,
                    Value = k.Id.ToString()
                });
            return View();
        }

        // SİLME (GET)
        public IActionResult Sil(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Drone? droneVt = _droneRepository.Get(u => u.Id == id, includeProps: "DroneTuru");
            if (droneVt == null)
            {
                return NotFound();
            }
            return View(droneVt);
        }

        // SİLME (POST)
        [HttpPost, ActionName("Sil")]
        public IActionResult SilPOST(int? id)
        {
            Drone? drone = _droneRepository.Get(u => u.Id == id);
            if (drone == null)
            {
                return NotFound();
            }

            // Kayıt silinirken varsa sunucudaki resmini de sil
            if (!string.IsNullOrEmpty(drone.ResimUrl))
            {
                var eskiResimYolu = Path.Combine(_webHostEnvironment.WebRootPath, drone.ResimUrl.TrimStart('\\'));
                if (System.IO.File.Exists(eskiResimYolu))
                {
                    System.IO.File.Delete(eskiResimYolu);
                }
            }

            _droneRepository.Sil(drone);
            _droneRepository.Kaydet();
            TempData["basarili"] = "Drone envanterden silindi!";
            return RedirectToAction("Index");
        }
    }
}