namespace delivery.Shared.DTOs
{
    public class CrearPedidoDto
    {
        public string Usuario { get; set; }

        public string Restaurante { get; set; }

        public string Zona { get; set; }

        public decimal Monto { get; set; }

        public int CantidadProductos { get; set; }
    }
}