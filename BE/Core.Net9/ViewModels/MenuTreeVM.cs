using DefaultRepository.Models.BaseModels;

namespace Core.Net9.ViewModels
{
    public class MenuTreeVM
    {
        public MenuTreeVM(MenuTreeVM model)
        {
            Id = model.Id;
            Label = model.Text;
            Text = model.Text;
            Link = model.Link;
            Icon = model.Icon;
        }

        public MenuTreeVM(Menu model)
        {
            Id = model.Id;
            Label = model.Name;
            Text = model.Name;
            Link = model.Path ?? "";
            Icon = model.Icon ?? "";
            ParentId = model.ParentId;
        }
        
        public MenuTreeVM(string text)
        {
            var index = text.LastIndexOf("-");
            Label = text.Substring(0, index);
            Text = text;
        }

        public string Id { get; set; }

        public string Label { get; set; }

        public string Text { get; set; }

        public List<MenuTreeVM> Children { get; set; }

        public List<MenuTreeVM> SubItems { get; set; } = new List<MenuTreeVM>();

        public State State { get; set; } = new State();

        public bool Opened { get; set; } = false;

        public string ParentId { get; set; }= "";

        public string Link { get; set; } = "";

        public string Icon { get; set; } = "";

        public bool Selected { get; set; } = false;
    }

    public class MenuTreeVMShort {
        public string Id { get; set; }

        public string Label { get; set; }
    }

    public class State
    {
        public bool Expanded { get; set; } = false;
    }
}