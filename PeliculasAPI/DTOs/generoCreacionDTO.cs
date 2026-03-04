using PeliculasAPI.Validaciones;
using System.ComponentModel.DataAnnotations;

namespace PeliculasAPI.DTOs
{
    public class generoCreacionDTO
    {
        [Required(ErrorMessage = "El campo{0} es requerido")]
        [StringLength(50, ErrorMessage = "El campo {0} debe tener 10 caracteres o menos")]
        [PrimeraLetraMayuscula]
        public required string Nombre { get; set; }
    }
}
