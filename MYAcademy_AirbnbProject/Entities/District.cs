using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_AirbnbProject.Entities
{
    public class District
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]

        public string DistrictId { get; set; }
        public string DistrictNameEn { get; set; }
        public string DistrictNameDe { get; set; }
        public string DescriptionEn { get; set; }
        public string DescriptionDe { get; set; }
        

        public string DistrictName { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; } 

    }
}
