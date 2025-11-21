using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Core.Net9.Models.BaseModels
{
    public class CoreModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Name { get; set; }

    }

    public class CoreModelShort
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string SoCccd { get; set; }

        public DateTime NgaySinh { get; set; }

        public string Email { get; set; }

    }
    public class CoreModelShortView
    {

        public string Id { get; set; }

        public string Name { get; set; }

        public string SoCccd { get; set; }

        public DateTime NgaySinh { get; set; }

        public string Email { get; set; }
    }
}

public class DonViSync
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    public string MaCoQuan { get; set; }

    public string Ten { get; set; }

    public string DonViCha { get; set; }

    public int CapDV { get; set; }
}