using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace LibrosAPI.Models
{
    public class Libro
    {
        [BsonId]
        public ObjectId InternalId { get; set; }
        [BsonElement("id")]
        public Guid Id { get; set; }
        [BsonElement("titulo")]
        public string? Titulo { get; set; }
        [BsonElement("cantidadPaginas")]
        public int CantidadPaginas { get; set; }
        [BsonElement("editorial")]
        public string? Editorial { get; set; }
        [BsonElement("isbn")]
        public string? Isbn { get; set; }
        [BsonElement("costo")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Costo { get; set; }
    }
}
