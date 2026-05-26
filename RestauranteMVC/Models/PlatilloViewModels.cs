using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace RestauranteMVC.Models
{
    // Modelo para mostrar la lista de platillos que viene de la API
    public class PlatilloViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public bool Disponible { get; set; }
        public string? ImagenUrl { get; set; }
    }

    // Modelo para enviar datos desde el formulario HTML hacia la API
    public class PlatilloCreateViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria")]
        public string Categoria { get; set; } = string.Empty;

        public bool Disponible { get; set; } = true;

        // Propiedad clave para recibir el archivo del formulario web
        public IFormFile? Imagen { get; set; }
    }
}