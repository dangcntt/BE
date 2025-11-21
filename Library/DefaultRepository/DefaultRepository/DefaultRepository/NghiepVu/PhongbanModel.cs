using DefaultRepository.Models.BaseModels;

namespace DefaultRepository.NghiepVu
{
    public class PhongBanModel : Audit,TEntity<string>
    {
        public string Name { get; set; }
        public  string IdDonViCha { get ; set;  }
        public  string IdPhongBanCha { get ; set;  }
        
        public int Sort { get; set; }
    }

    public class PhongBanModelShort 
    {
        public string Id { get; set; }
        public string Name { get; set; }
        

    }
}
