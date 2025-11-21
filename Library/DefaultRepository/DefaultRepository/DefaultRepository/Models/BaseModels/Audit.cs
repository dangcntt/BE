using System;
using DefaultRepository.Constant;
using MongoDB.Bson.Serialization.Attributes;

namespace DefaultRepository.Models.BaseModels
{
    public class Audit  
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string Id { get; set; }
        
        public DateTime? CreatedAt { get; set; } = DateTime.Now;
        
        [BsonIgnore]
        public string CreatedAtShow
        {
            get { return CreatedAt.HasValue ? CreatedAt.Value.ToLocalTime().ToString(FormatTime.FORMAT_DATE) : ""; }
        }
        
        public string CreatedBy { get; set; }
        
    

        public DateTime? ModifiedAt { get; set; } = DateTime.Now;
    
        
        [BsonIgnore]
        public string LastModifiedShow
        {
            get { return ModifiedAt.HasValue ? ModifiedAt.Value.ToLocalTime().ToString(FormatTime.FORMAT_DATE) : ""; }
        }
        public string ModifiedBy { get; set; }
     
    
        
        
        [BsonDefaultValue(false)]
        public bool IsDeleted { get; set; }
       
    
    }


    
    
}
