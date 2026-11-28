using IhaEnvanterSistemi.Utility;

namespace IhaEnvanterSistemi.Models
{
    public class DroneRepository : Repository<Drone>, IDroneRepository
    {
        private readonly UygulamaDbContext _uygulamaDbContext;

        public DroneRepository(UygulamaDbContext uygulamaDbContext) : base(uygulamaDbContext)
        {
            _uygulamaDbContext = uygulamaDbContext;
        }

        public void Guncelle(Drone drone)
        {
            _uygulamaDbContext.Update(drone);
        }

        public void Kaydet()
        {
            _uygulamaDbContext.SaveChanges();
        }
    }
}
