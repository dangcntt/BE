using System.Reflection;
using DefaultRepository.Common;

namespace Core.Net9.ViewModels
{
    public class CategoryViewModel
    {
        public string Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; } 

        public int? Sort { get; set; }

        public CategoryViewModel(CommonModel model)
        {
            Type type = typeof(CategoryViewModel);
            foreach (PropertyInfo propertyInfo in type.GetProperties())
            {
                try
                {
                    var value = model.GetType().GetProperty(propertyInfo.Name).GetValue(model, null);
                    propertyInfo.SetValue(this, value);
                }
                catch (Exception) { }
            }
        }
    }
}
