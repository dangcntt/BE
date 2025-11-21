using System.Collections.Generic;

namespace Core.Net9.ViewModels
{
    public class GetFileNameViewModel
    {
        public class ItemComomModel
        {
            public string Code { get; set; }

            public string Name { get; set; }

            public bool IsAdmin { get; set; }
        }


        public static List<ItemComomModel> listCommon = new List<ItemComomModel>
        {
            /*new ItemComomModel { Code = "0", Name = "", IsAdmin = true },*/

        };

    }
}
