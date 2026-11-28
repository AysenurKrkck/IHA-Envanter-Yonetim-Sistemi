namespace IhaEnvanterSistemi.Models
{
    public interface IDroneRepository : IRepository<Drone>
    {
        void Guncelle(Drone drone);
        void Kaydet();
    }
}
