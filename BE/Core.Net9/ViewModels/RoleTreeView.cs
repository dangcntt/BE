using DefaultRepository.Models.BaseModels;

namespace Core.Net9.ViewModels
{
    public class RoleTreeVM
    {
        public RoleTreeVM(string id, string label)
        {
            Id = id;
            Label = label;
        }

        public RoleTreeVM(RoleTreeVM model)
        {
            Id = model.Id;
            Label = model.Label;
        }

        public RoleTreeVM(UnitRole model)
        {
            Id = model.Id;
            Label = model.Name;
            Code = model.Code;
            Selected = false;
            Opened = false;
        }

        public string Id { get; set; }

        public string Label { get; set; }

        public string Code { get; set; }

        public bool Selected { get; set; } = false;

        public bool Opened { get; set; } = false;
        
        public List<RoleTreeVM> Children { get; set; }
    }
}