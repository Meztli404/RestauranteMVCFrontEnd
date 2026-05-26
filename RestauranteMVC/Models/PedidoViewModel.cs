using System.ComponentModel.DataAnnotations;

namespace RestauranteMVC.Models
{
    // ================= MODELOS PARA LEER DE LA API =================
    public class PedidoViewModel
    {
        public int Id { get; set; }
        public string Mesa { get; set; } = string.Empty;
        public string? ClienteNombre { get; set; }
        public int? ClienteId { get; set; }
        public DateTime FechaHora { get; set; }
        public string Estado { get; set; } = string.Empty; // Pendiente, Preparando, Servido, Pagado, Cancelado
        public decimal Total { get; set; }
        public List<PedidoDetalleViewModel> Detalles { get; set; } = new();
        public VentaInfoViewModel? Venta { get; set; }
    }

    public class VentaInfoViewModel
    {
        public decimal MontoPagado { get; set; }
        public decimal DeudaRestante { get; set; }
    }

    public class PedidoDetalleViewModel
    {
        public int Id { get; set; }
        public int PlatilloId { get; set; }
        public string PlatilloNombre { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public string? Notas { get; set; }
    }

    // ================= MODELOS PARA ENVIAR A LA API (CREAR) =================
    public class PedidoCreateViewModel
    {
        [Required(ErrorMessage = "Debes indicar la mesa o si es para llevar.")]
        public string Mesa { get; set; } = string.Empty;

        public int? ClienteId { get; set; } // Opcional, por si quieren asociarlo a un cliente frecuente

        // Lista de platillos que el mesero va a agregar a la orden
        public List<PedidoDetalleCreateViewModel> Detalles { get; set; } = new();
    }

    public class PedidoDetalleCreateViewModel
    {
        public int PlatilloId { get; set; }
        public int Cantidad { get; set; }
        public string? Notas { get; set; } // Ej: "Sin cebolla", "Término medio"
    }
}