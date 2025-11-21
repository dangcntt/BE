namespace DefaultRepository.Models.BaseModels
{
    public class Model
    {
        public string Id { get; set; }
        
        public string Name { get; set;  }
        
        public string Code { get; set;  }
        
        public string Description { get; set;  }
     
        
        public Model(string Id , string Name, string Code, string Description)
        {
            this.Id = Id;
            this.Name= Name;
            this.Code = Code;
            this.Description = Description;
        }
    }
    

}
