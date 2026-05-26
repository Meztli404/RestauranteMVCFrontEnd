namespace RestauranteMVC.Models
{
    public class VentaViewModel
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public string Mesa { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public decimal MontoPagado { get; set; }
        public decimal Cambio { get; set; }
        public decimal Neto { get; set; }
        public decimal Deuda { get; set; }
    }

    public class CobroViewModel
    {
        public int PedidoId { get; set; }
        public string Mesa { get; set; } = string.Empty;
        public string ClienteNombre { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public decimal MontoPagado { get; set; }
    }

    public class CorteAbonoViewModel
    {
        public int Id { get; set; }
        public int? PedidoId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
    }

    public class CorteCajaViewModel
    {
        public List<VentaViewModel> Ventas { get; set; } = new();
        public List<CorteAbonoViewModel> Abonos { get; set; } = new();
        public decimal TotalVentasBruto { get; set; }
        public decimal TotalCambio { get; set; }
        public decimal TotalVentasNeto { get; set; }
        public decimal TotalAbonos { get; set; }
        public decimal IngresoRealCaja { get; set; }
    }
}