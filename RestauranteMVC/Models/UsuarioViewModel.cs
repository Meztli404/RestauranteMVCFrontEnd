using System.ComponentModel.DataAnnotations;

namespace RestauranteMVC.Models
{
    public class UsuarioViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public string Rol { get; set; } = string.Empty;
        public string? ImagenUrl { get; set; }
    }

    public class UsuarioCreateViewModel
    {
        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Rol { get; set; } = "Mesero";

        public IFormFile? Imagen { get; set; }
    }

    public class UsuarioUpdateViewModel
    {
        [Required]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        public bool Activo { get; set; }

        [Required]
        public string Rol { get; set; } = string.Empty;

        public IFormFile? Imagen { get; set; }
    }
}
