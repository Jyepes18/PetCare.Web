using System.ComponentModel.DataAnnotations;

namespace PetCare.Web.Models;

public sealed class Registration
{
    [Required(ErrorMessage = "Ingresa tu nombre."), MaxLength(150, ErrorMessage = "Utiliza hasta 150 caracteres.")]
    public string Nombre { get; set; } = "";
    [Required(ErrorMessage = "Ingresa tu correo."), EmailAddress(ErrorMessage = "Ingresa un correo válido."), MaxLength(150, ErrorMessage = "Utiliza hasta 150 caracteres.")]
    public string Correo { get; set; } = "";
    [Required(ErrorMessage = "Ingresa tu contraseña."), MinLength(6, ErrorMessage = "Utiliza al menos seis caracteres.")]
    public string Contrasena { get; set; } = "";
    [Compare(nameof(Contrasena), ErrorMessage = "Las contraseñas deben coincidir.")]
    public string Confirmar { get; set; } = "";
    public TipoUsuario TipoUsuario { get; set; } = TipoUsuario.Cliente;
}