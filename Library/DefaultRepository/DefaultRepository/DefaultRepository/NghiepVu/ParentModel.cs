using DefaultRepository.Models.BaseModels;

namespace DefaultRepository.NghiepVu
{
    public class ParentModel : Audit ,TEntity<string>
    {
        public string Name { get; set; }
        public  string IdParent { get ; set;  }
        
        public  string Code { get; set; }
        public int Sort { get; set; }
        public int Level { get; set; }
    }

    public class TrinhDoModelShort 
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
}
