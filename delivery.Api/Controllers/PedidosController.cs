using delivery.Shared.DTOs;
using delivery.Shared.Interfaces;
using delivery.Shared.Models;

using Microsoft.AspNetCore.Mvc;

namespace delivery.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidosRepository _repository;

        public PedidosController(IPedidosRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult ObtenerTodos(
            int pagina = 1,
            int cantidad = 100)
                {
                    var pedidos = _repository.ObtenerPagina(pagina, cantidad);

                    var total = _repository.ObtenerTodos().Count;

                    return Ok(new
                    {
                        Total = total,
                        Pagina = pagina,
                        Cantidad = cantidad,
                        Datos = pedidos
                    });
            }

        [HttpGet("dashboard")]
        public IActionResult Dashboard()
        {
            return Ok(_repository.ObtenerDashboard());
        }

        [HttpPost]
        public IActionResult CrearPedido(CrearPedidoDto dto)
        {
            Pedido pedido = new Pedido
            {
                Usuario = dto.Usuario,
                Restaurante = dto.Restaurante,
                Zona = dto.Zona,
                Monto = dto.Monto,
                CantidadProductos = dto.CantidadProductos,
                Estado = "Pendiente",
                Fecha = DateTime.Now
            };

            _repository.CrearPedido(pedido);

            return Ok(pedido);
        }

        [HttpPost("masivos/{cantidad}")]
        public IActionResult GenerarMasivos(int cantidad)
        {
            Random random = new Random();

            string[] usuarios =
            {
                "Carlos",
                "Ana",
                "Luis",
                "Maria",
                "Pedro",
                "Sofia"
            };

            string[] restaurantes =
            {
                "Pizza Hut",
                "Bigos",
                "Burger King",
                "KFC",
                "Wendys",
                "Little Caesars"
            };

            string[] zonas =
            {
                "Centro",
                "Norte",
                "Sur",
                "Este",
                "Oeste"
            };

            List<Pedido> pedidos = new();

            for (int i = 0; i < cantidad; i++)
            {
                pedidos.Add(new Pedido
                {
                    Usuario = usuarios[random.Next(usuarios.Length)],
                    Restaurante = restaurantes[random.Next(restaurantes.Length)],
                    Zona = zonas[random.Next(zonas.Length)],
                    Monto = random.Next(150, 1200),
                    CantidadProductos = random.Next(1, 8),
                    Estado = "Pendiente",
                    Fecha = DateTime.Now
                });
            }

            _repository.GenerarPedidosMasivos(pedidos);

            return Ok(new
            {
                Mensaje = $"{cantidad} pedidos generados correctamente."
            });
        }
    }
}