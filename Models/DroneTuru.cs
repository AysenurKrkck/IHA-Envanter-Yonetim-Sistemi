using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace IhaEnvanterSistemi.Models
{
    public class DroneTuru
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Drone türü adı boş bırakılamaz!")]
        [MaxLength(30, ErrorMessage = "En fazla 30 karakter girebilirsiniz.")]
        [DisplayName("Drone Türü Adı")]
        public string? Ad { get; set; }
    }
}
