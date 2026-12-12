using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_AirbnbProject.Entities
{
    public class Admin
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string AdminId { get; set; }

        public string UserName { get; set; }
        public string FullName { get; set; }
        public string PasswordHash { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
