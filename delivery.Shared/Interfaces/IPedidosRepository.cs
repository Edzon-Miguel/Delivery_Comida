using delivery.Shared.Models;
using System.Collections.Generic;

namespace delivery.Shared.Interfaces
{
    public interface IPedidosRepository
    {
        void CrearPedido(Pedido pedido);

        List<Pedido> ObtenerTodos();

        List<Pedido> ObtenerPagina(int pagina, int cantidad);

        Dictionary<string, object> ObtenerDashboard();

        void GenerarPedidosMasivos(List<Pedido> pedidos);
    }
}