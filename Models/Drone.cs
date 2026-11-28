using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace IhaEnvanterSistemi.Models
{
    public class Drone
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Drone modeli boş bırakılamaz!")]
        [DisplayName("Model Adı")]
        public string? ModelAdi { get; set; }

        [Required(ErrorMessage = "Üretici firma boş bırakılamaz!")]
        [DisplayName("Üretici / Marka")]
        public string? Uretici { get; set; }

        [Required(ErrorMessage = "Teknik açıklama gereklidir!")]
        [DisplayName("Teknik Özellikler")]
        public string? Aciklama { get; set; }

        [Required(ErrorMessage = "Uçuş süresi girilmelidir!")]
        [Range(1, 300, ErrorMessage = "Uçuş süresi 1 ile 300 dakika arasında olmalıdır.")]
        [DisplayName("Maks. Uçuş Süresi (dk)")]
        public int UcusSuresi { get; set; }

        [Required(ErrorMessage = "Fiyat alanı zorunludur!")]
        [Range(1000, 500000, ErrorMessage = "Fiyat 1.000 ile 500.000 TL arasında olmalıdır.")]
        [DisplayName("Birim Fiyat (TL)")]
        public double Fiyat { get; set; }

        [ValidateNever]
        [DisplayName("Görsel URL")]
        public string? ResimUrl { get; set; }

        // Foreign Key (DroneTuru tablosuna bağlantı)
        [DisplayName("Drone Türü")]
        public int DroneTuruId { get; set; }

        [ForeignKey("DroneTuruId")]
        [ValidateNever]
        public DroneTuru? DroneTuru { get; set; }

        [Required(ErrorMessage = "SHGM sınıfı seçimi zorunludur!")]
        [DisplayName("SHGM Sınıfı")]
        public string ShgmSinifi { get; set; } = "İHA-0";
    }
}
