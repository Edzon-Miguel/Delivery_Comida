using delivery.Infraestructura.Kafka;
using delivery.Shared.Interfaces;
using delivery.Shared.Models;

using MongoDB.Driver;
using System.Linq;

namespace delivery.Infraestructura.Repositories
{
    public class PedidoMongoRepository : IPedidosRepository
    {
        private readonly IMongoCollection<Pedido> _pedidos;
        private readonly KafkaProducer _producer;

        public PedidoMongoRepository(KafkaProducer producer)
        {
            _producer = producer;

            var cliente = new MongoClient("mongodb://localhost:27017");

            var baseDatos = cliente.GetDatabase("DeliveryDB");

            _pedidos = baseDatos.GetCollection<Pedido>("Pedidos");
        }

        public void CrearPedido(Pedido pedido)
        {
            _pedidos.InsertOne(pedido);

            _producer.EnviarPedido(pedido).Wait();
        }

        public List<Pedido> ObtenerTodos()
        {
            return _pedidos.Find(_ => true).ToList();
        }

        // NUEVO MÉTODO PARA PAGINACIÓN
        public List<Pedido> ObtenerPagina(int pagina, int cantidad)
        {
            return _pedidos
                .Find(_ => true)
                .SortByDescending(x => x.Fecha)
                .Skip((pagina - 1) * cantidad)
                .Limit(cantidad)
                .ToList();
        }

        public Dictionary<string, object> ObtenerDashboard()
        {
            var pedidos = ObtenerTodos();

            var pedidosPorZona = pedidos
                .GroupBy(x => x.Zona)
                .Select(x => new
                {
                    Zona = x.Key,
                    Cantidad = x.Count()
                })
                .ToList();

            var montoPorZona = pedidos
                .GroupBy(x => x.Zona)
                .Select(x => new
                {
                    Zona = x.Key,
                    Monto = x.Sum(p => p.Monto)
                })
                .ToList();

            var topRestaurantes = pedidos
                .GroupBy(x => x.Restaurante)
                .Select(x => new
                {
                    Restaurante = x.Key,
                    Cantidad = x.Count()
                })
                .OrderByDescending(x => x.Cantidad)
                .Take(5)
                .ToList();

            var saturacionZona = pedidos
                .GroupBy(x => x.Zona)
                .Select(x => new
                {
                    Zona = x.Key,
                    Cantidad = x.Count(),
                    Capacidad = 300,
                    Porcentaje = Math.Round(
                        (double)x.Count() / 300 * 100,
                        1)
                })
                .ToList();

            return new Dictionary<string, object>
            {
                { "TotalPedidos", pedidos.Count },

                { "TotalMonto", pedidos.Sum(x => x.Monto) },

                { "ZonasActivas",
                    pedidos.Select(x => x.Zona).Distinct().Count()
                },

                { "TotalRestaurantes",
                    pedidos.Select(x => x.Restaurante).Distinct().Count()
                },

                { "PedidosPorZona", pedidosPorZona },

                { "MontoPorZona", montoPorZona },

                { "TopRestaurantes", topRestaurantes },

                { "SaturacionZona", saturacionZona }
            };
        }

        public void GenerarPedidosMasivos(List<Pedido> pedidos)
        {
            _pedidos.InsertMany(pedidos);
        }
    }
}