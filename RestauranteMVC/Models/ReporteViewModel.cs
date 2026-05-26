namespace RestauranteMVC.Models
{
    public class ReporteFinancieroViewModel
    {
        public string FechaInicio { get; set; } = string.Empty;
        public string FechaFin { get; set; } = string.Empty;
        public ResumenReporte Resumen { get; set; } = new();
        public List<VentaPorDiaViewModel> VentasPorDia { get; set; } = new();
    }

    public class ResumenReporte
    {
        public decimal TotalIngresos { get; set; }
        public decimal TotalIngresosVentas { get; set; }
        public decimal TotalAbonos { get; set; }
        public int TotalVentas { get; set; }
        public decimal TotalDeudaGenerada { get; set; }
        public decimal TotalCambioDevuelto { get; set; }
    }

    public class VentaPorDiaViewModel
    {
        public string Fecha { get; set; } = string.Empty;
        public decimal Ingresos { get; set; }
        public int Cantidad { get; set; }
    }

    public class ReportePlatillosViewModel
    {
        public string FechaInicio { get; set; } = string.Empty;
        public string FechaFin { get; set; } = string.Empty;
        public List<PlatilloReporteViewModel> Platillos { get; set; } = new();
    }

    public class PlatilloReporteViewModel
    {
        public string Platillo { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public int CantidadVendida { get; set; }
        public decimal TotalGenerado { get; set; }
    }
}
