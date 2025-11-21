#nullable enable
using DefaultRepository.Models.BaseModels;

namespace DefaultRepository.Common
{
    public class CommonModel: Audit ,  IIdEntity<string>, TEntity<string>
    {
        public CommonModel()
        {
        }

        public CommonModel(string code, string name)
        {
            Code = code;
            Name = name;
        }
        public string Name { get; set; }
        public  string Code { get; set; } // Code của hệ thống mới của mình 
        public string Description { get; set; }
        public int Sort { get; set; }
        public string OldId { get; set; }
        
        public string QGCode { get; set; } // Code hệ thống Quốc Gia khi quốc gia thay đổi code này thay đổi
        
        public CommonQGModel CommonQgModel { get; set; } //  Đồng bộ giữa danh mục quốc gia và danh mục của mình
        
        public string ParentId { get; set; }
    }
    
    
    
    public class CommonTestModel  : Audit , IIdEntity<string>
    {
        public string Name { get; set; }
        public  string Code { get; set; }
        public string Description { get; set; }
        public int Sort { get; set; }
    }
    public class CommonModelShort
    {        
        public string Id { get; set;  }
             
        public string Name { get; set; }
        
        public string Code { get; set; }
        
        
        public string QGCode { get; set; }
        

        public CommonModelShort(){}

        public CommonModelShort(string id, string name, string code , string qgCode)
        {
            Id = id;
            Name = name;
            Code = code;
            QGCode = qgCode;
        }
    }
    
    
    
    public class CommonQGModel
    {
        public string Name { get; set; }
        
        public string Code { get; set; }
    }
}