using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace delivery.Shared.Models
{
    public class Pedido
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Usuario { get; set; }

        public string Restaurante { get; set; }

        public string Zona { get; set; }

        public decimal Monto { get; set; }

        public int CantidadProductos { get; set; }

        public string Estado { get; set; }

        public DateTime Fecha { get; set; }
    }
}