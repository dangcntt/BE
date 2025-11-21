using System.Collections.Generic;
using DefaultRepository.Models.BaseModels;
using MongoDB.Bson.Serialization.Attributes;

namespace DefaultRepository.Models.BaseModels
{
    public class Menu : Audit, TEntity<string>
    {
        // [BsonId]
        // [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        // public string Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string Icon { get; set; }


        public string Action { get; set; } = "read"; 
        
        public string Resource { get; set; }
        public string ParentId { get; set; }
        public int Level { get; set; }
        public int Sort { get; set; }

        public List<string> ListAction { get; set;  }

        [BsonIgnore]
        public bool Selected { get; set; } = false;
        [BsonIgnore]
        public bool IsChecked { get; set; } = false;
        
        
    }


    public class MenuShort
    {
        public string Id { get; set; }
        public long SoLuong { get; set; }
    }
}