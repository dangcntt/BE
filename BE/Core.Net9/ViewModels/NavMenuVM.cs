using DefaultRepository.Models.BaseModels;

namespace Core.Net9.ViewModels
{
    public class NavMenuVM
    {
        public NavMenuVM(Menu model)
        {
            if (model == null)
                 return;
            Id = model.Id ;
            Title = model.Name ;
            Icon =   model.Icon;
            // ParentId = model.ParentId ?? "";
            Route = string.IsNullOrEmpty(model.Path) ? "/" : model.Path;
            Action = model.Action;
            Resource = model.Resource;
        }

        public string Id { get; set; }

        public string Title { get; set; }

        public string Icon { get; set; }

        // public string ParentId { get; set; }

        public string Route { get; set; }
        
        public string Resource { get; set; }
        
        public string Action { get; set; }

        public List<NavMenuVM> Children { get; set; } 
    }
}