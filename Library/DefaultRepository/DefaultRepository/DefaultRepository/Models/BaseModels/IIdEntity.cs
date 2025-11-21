using System;
using MongoDB.Bson.Serialization.Attributes;

namespace DefaultRepository.Models.BaseModels
{
    public interface IIdEntity<T> 
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        T Id { get; set; }
        DateTime? CreatedAt { get; set; }
        DateTime? ModifiedAt { get; set; }
        string CreatedBy { get; set; } 
        string ModifiedBy { get; set; }
        string Name { get; set; }
        
        string Code { get; set; }
        bool IsDeleted { get; set; }
        int Sort { get; set; }
    }
}