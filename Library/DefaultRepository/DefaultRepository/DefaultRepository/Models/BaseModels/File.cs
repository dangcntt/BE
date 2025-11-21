namespace DefaultRepository.Models.BaseModels
{
    public class File : Audit, TEntity<string>
    {
        // [BsonId]
        // [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        // public string Id { get; set; }

        public string FileName { get; set; }
        public string SaveName { get; set; }
        public string Path { get; set; }
        
        public string PathFolder { get; set; }
        public long Size { get; set; }
        public string Ext { get; set; }
        public int index { get; set;  }

        public bool IsMinio { get; set; } 
        public string idCanBo { get; set;  } 
        // public string type { get; set; } 
        // public string Thumbnail { get; set; }
    }

    public class FileShort
    {
        public string FileId { get; set; }
        public string FileName { get; set; }
        
        public  string Ext { get; set;  }
    }
}