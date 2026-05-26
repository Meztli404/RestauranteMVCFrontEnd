using System.ComponentModel.DataAnnotations;

namespace RestauranteMVC.Models
{
    public class DeudaPendienteViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public decimal DeudaPendiente { get; set; }
        public List<DeudaTicketViewModel> Tickets { get; set; } = new();
    }

    public class DeudaTicketViewModel
    {
        public int PedidoId { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public decimal MontoPagado { get; set; }
        public decimal DeudaGenerada { get; set; }
    }

    // Modelo para mostrar la lista de clientes (recibido de la API)
    // Modelo para mostrar la lista de clientes (recibido de la API)
    public class ClienteViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public decimal DeudaPendiente { get; set; }
    }

    // Modelo para enviar datos (Crear/Editar) hacia la API
    public class ClienteCreateViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Formato de teléfono no válido")]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Formato de correo no válido")]
        public string? Email { get; set; }
    }
    public class ClienteDetallesViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public decimal DeudaPendiente { get; set; }
        public List<DeudaViewModel> HistorialDeudas { get; set; } = new();
    }

    public class AbonoViewModel
    {
        public decimal Monto { get; set; }
    }

    public class DeudaViewModel
    {
        public int PedidoId { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public decimal MontoPagado { get; set; }
        public decimal DeudaGenerada { get; set; }
    }
}