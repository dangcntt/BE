using DefaultRepository.Models.BaseModels;
using MongoDB.Bson.Serialization.Attributes;

namespace DefaultRepository.NghiepVu
{
    public class DonVi : Audit, TEntity<string>
    {
        public string MaCoQuan { get; set; }
        public string Ten { get; set; }
        
        public string DonViCha { get; set; }
        
        public string MaCoQuanCha { get; set; }
        public int CapDV { get; set; }
        public string OldId { get; set; }
        
        [BsonDefaultValue(false)]
        public bool IsSyncQG { get; set; }
        
        public int Sort { get; set; }
        public bool IsSyncDashboard { get; set; } = false;
    }

    public class DonViShort 
    {
      /*[BsonId]
      [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]*/
        public string Id { get; set; }
        public string Ten { get; set; }

        public string MaCoQuan { get; set; }
        
        public bool IsSyncQG { get; set; }

        public DonViShort(string id , string ten)
        {
            Id = id;
            Ten = ten;
            
        }

        public DonViShort()
        {
        }

        public DonViShort(DonVi donVi)
        {
            Id = donVi.Id;
            Ten = donVi.Ten;
            MaCoQuan = donVi.MaCoQuan;
            IsSyncQG = donVi.IsSyncQG;
        }
        public DonViShort(string id, string ten , string maCoQuan , bool isSyncQg )
        {
            Id = id;
            Ten = ten;
            MaCoQuan = maCoQuan;
            IsSyncQG = isSyncQg;
        }
        
        
    }
    
    public class DonViTest
    {
        /*[BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]*/
        public string Id { get; set; }
        
        public string MaCoQuan { get; set; }
        public string Ten { get; set; }
        
        public string DonViCha { get; set; }
        
        public int CapDV { get; set; }
    }
    
    
}