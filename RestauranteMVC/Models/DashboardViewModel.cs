namespace RestauranteMVC.Models
{
    public class DashboardViewModel
    {
        public KpisData Kpis { get; set; } = new KpisData();
        public List<GraficaPlatillo> GraficaPlatillos { get; set; } = new List<GraficaPlatillo>();
        public List<GraficaVenta> GraficaVentas { get; set; } = new List<GraficaVenta>();
    }

    public class KpisData
    {
        public decimal VentasDelMes { get; set; }
        public int PedidosHoy { get; set; }
        public decimal DeudaPorCobrar { get; set; }
    }

    public class GraficaPlatillo
    {
        public string Platillo { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }

    public class GraficaVenta
    {
        public string Fecha { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }
}