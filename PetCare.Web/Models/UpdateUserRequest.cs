using System.ComponentModel.DataAnnotations;

namespace PetCare.Web.Models;

public class UpdateUserRequest
{
    [Required(ErrorMessage = "Ingresa tu nombre."), MaxLength(150, ErrorMessage = "Utiliza hasta 150 caracteres.")]
    public required string Nombre { get; set; }
    [Required(ErrorMessage = "Ingresa tu correo."), EmailAddress(ErrorMessage = "Ingresa un correo válido."), MaxLength(150, ErrorMessage = "Utiliza hasta 150 caracteres.")]
    public required string Correo { get; set; }
    public required TipoUsuario TipoUsuario { get; set; }
}