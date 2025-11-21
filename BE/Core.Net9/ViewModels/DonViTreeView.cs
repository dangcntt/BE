using DefaultRepository.NghiepVu;

namespace Core.Net9.ViewModels
{
    public class DonViTreeVM
    {
        public DonViTreeVM(string id, string label)
        {
            Id = id;
            Label = label;
        }

        public DonViTreeVM(DonViTreeVM model)
        {
            Id = model.Id;
            Label = model.Label;
        }

        public DonViTreeVM(DonVi model)
        {
            Id = model.Id;
            Label = model.Ten;
            MaCoQuan = model.MaCoQuan;
            Selected = false;
            Opened = model.CapDV==1 ?true:false;
            IsSyncQG = model.IsSyncQG;
        }

        public string Id { get; set; }

        public string Label { get; set; }

        public int CapDV { get; set; }

        public string MaCoQuan { get; set; }

        public bool Selected { get; set; } = false;

        public bool Opened { get; set; } = false;
        
        public bool IsSyncQG { get; set; }

        public List<DonViTreeVM> Children { get; set; }
    }
    
    public class DonViTestTreeVM
    {
        public DonViTestTreeVM(DonVi model)
        {
            Id = model.Id;
            Label = model.Ten;
            MaCoQuan = model.MaCoQuan;
            CapDV = model.CapDV;
        }

        public string Id { get; set; }

        public string Label { get; set; }

        public int CapDV { get; set; }

        public string MaCoQuan { get; set; }

        public List<DonViTestTreeVM> Children { get; set; }
    }
}