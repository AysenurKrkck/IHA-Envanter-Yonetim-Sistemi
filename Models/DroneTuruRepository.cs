using IhaEnvanterSistemi.Utility;

namespace IhaEnvanterSistemi.Models
{
    public class DroneTuruRepository : Repository<DroneTuru>, IDroneTuruRepository
    {
        private readonly UygulamaDbContext _uygulamaDbContext;

        public DroneTuruRepository(UygulamaDbContext uygulamaDbContext) : base(uygulamaDbContext)
        {
            _uygulamaDbContext = uygulamaDbContext;
        }

        public void Guncelle(DroneTuru droneTuru)
        {
            _uygulamaDbContext.Update(droneTuru);
        }

        public void Kaydet()
        {
            _uygulamaDbContext.SaveChanges();
        }
    }
}
