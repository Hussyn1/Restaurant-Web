using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace WebApplication2.Models;


public class Reservation
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
        public DateTime Date { get; set; }
    public string Time { get; set; } // Use "HH:mm" format
    public int People { get; set; }
    public string Message { get; set; }
}
