using DefaultRepository.NghiepVu;
using MongoDB.Driver;

namespace Core.Net9.Constant
{
    public class Projection
    {
        public static ProjectionDefinition<DonVi> projectionDonVi = Builders<DonVi>.Projection
            .Include(x => x.Id)
            .Include(x => x.Ten)
            .Include(x => x.MaCoQuan)
            .Include(x => x.DonViCha)
            .Include(x => x.CapDV);
        public static ProjectionDefinition<DonVi> projectionDonViCauHinh = Builders<DonVi>.Projection
           .Include(x => x.Id)
           .Include(x => x.Ten);
    }
}