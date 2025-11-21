using System.Collections.Generic;
using DefaultRepository.NghiepVu;

namespace DefaultRepository.Models.BaseModels
{
    public class UnitRole : Audit , TEntity<string>
    {
        public string Name { get; set; }
        public string Code { get; set; }
        
        public string Description { get; set; }
        public int Sort { get; set; }
        
        public bool IsSpecialUnit { get; set; } = false; // Nếu bằng true thì cho hiển thị don vi va donviId 

        public List<DonViShort> DonVis { get; set; } = new List<DonViShort>(); // Đơn vị ngoài đơn vị con 

        public List<string> DonViIds { get; set; } = new List<string>(); // Danh Sach ID don vi 

        public List<DonViShort> UnitUsing { get; set; } = new List<DonViShort>(); // Đơn vị sử dụng quyền được tạo


        public List<string> UnitUsingIds { get; set; } = new List<string>();  // Đơn vị sử dụng quyền được tạo string
        

        public bool IsOnlySeeMe { get; set; } = true; // Chỉ xem mình thông tin của tôi  ngược lại  bằng false xem được hết tất cả user của đơn vị đóa và đơn vị con. 


        public List<string> ListAction { get; set; } = new List<string>(); // Danh sách action của quyền  
        public List<string> ListMenu { get; set; } = new List<string>(); // Danh sách Menu

        public List<Subject> ListSubject { get; set; } = new List<Subject>(); // Danh sách action của quyền 


        public int Level { get; set; } 
    }

    public class UnitRoleShort 
    {
        public  string Id { get; set; }
        
        public string Name { get; set; }
        public string Code { get; set; }
        public bool IsSpecialUnit { get; set; }

        public bool IsOnlySeeMe { get; set; } = true;
        
        public int Level { get; set; }
        public List<Subject> ListSubject { get; set; } = new List<Subject>(); // Danh sách action của quyền 

        public List<string> ListMenu { get; set; } = new List<string>(); // Danh sách action của menu

        public List<string> DonViIds { get; set; } = new List<string>();  // Danh Sach ID don vi 

        public List<DonViShort> DonVis { get; set; } = new List<DonViShort>();// Danh Sach ID don vi 

        public List<DonViShort> UnitUsing { get; set; } = new List<DonViShort>();// Đơn vị sử dụng quyền được tạo
        
        public List<string> ListAction { get; set; } = new List<string>(); // Danh sách action của quyền  


        public List<string> UnitUsingIds { get; set; } = new List<string>(); // Đơn vị sử dụng quyền được tạo string
        
        public UnitRoleShort() {}


        public UnitRoleShort(string Id, string Name,string Code,
            bool IsSpecialUnit, bool isOnlySeeMe, List<Subject> listSubject,
            List<string> donViIds , List<string> listMenu , List<DonViShort> donVis
            , List<string> UnitUsingIds , List<DonViShort> UnitUsing ,List<string> listAction , int level
            )
        {
            this.Id = Id;
            this.Name = Name;
            this.Code = Code;
            this.IsSpecialUnit = IsSpecialUnit;
            this.IsOnlySeeMe = isOnlySeeMe;
            this.ListSubject = listSubject;
            this.DonViIds = donViIds != null ? donViIds : null;
            ListAction = listAction;
            ListMenu = listMenu;
            DonVis = donVis != null ? donVis : null;
            this.UnitUsing = UnitUsing != null ? UnitUsing : null;
            this.UnitUsingIds = UnitUsingIds != null ? UnitUsingIds : null;
            Level = level;
        }
        public UnitRoleShort(UnitRole unitRole)
        {
            Id = unitRole.Id;
            Code = unitRole.Code;
            Name = unitRole.Name;
            IsSpecialUnit = IsSpecialUnit;
            IsOnlySeeMe = unitRole.IsOnlySeeMe;
            ListSubject = unitRole.ListSubject;
            DonViIds = unitRole.DonViIds;
            ListAction = unitRole.ListAction;
            ListMenu = unitRole.ListMenu;
            DonVis = unitRole.DonVis;
            UnitUsing = unitRole.UnitUsing;
            UnitUsingIds = unitRole.UnitUsingIds;
            Level = unitRole.Level;
        }
        
        
    }
    
    
    public class UnitRoleTwoAttributes

    {
        public  string Id { get; set; }
        
        public string Name { get; set; }
        
        
        public UnitRoleTwoAttributes(string Id , string Name)
        {
            Id = Id;
            Name = Name;
       
        }


    }


    public class Subject
    {
        public  string action { get; set; }
        public  string subject { get; set; }
    } 
}