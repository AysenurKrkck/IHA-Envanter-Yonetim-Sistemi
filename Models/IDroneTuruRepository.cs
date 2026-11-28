namespace IhaEnvanterSistemi.Models
{
    public interface IDroneTuruRepository : IRepository<DroneTuru>
    {
        void Guncelle(DroneTuru droneTuru);
        void Kaydet();
    }
}
