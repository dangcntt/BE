using DefaultRepository.Models.BaseModels;

namespace Core.Net9.ViewModels
{
    public class MenuVM
    {
        public MenuVM(Menu model)
        {
            Id = model.Id;
            Name = model.Name;
            ListAction = model.ListAction;
            
        }

        public string Id { get; set; }

        public string Name { get; set; }

        public List<string> ListAction { get; set; }

        public List<customAction> ListActionShow { get; set; }

    }

    public class customAction
    {
        public string Action { get; set; }

        public string ActionShow { get; set; }
        
        public customAction(string action)
        {
            var index = action.IndexOf("-");
            Action = action;
            ActionShow = action.Substring(0, index);
        }
    }
}