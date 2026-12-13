using System.ComponentModel.DataAnnotations;

namespace PetCare.Web.Models;

public sealed class LoginRequest
{
    [Required(ErrorMessage = "Ingresa tu correo."), EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
    public string Correo { get; set; } = "";
    [Required(ErrorMessage = "Ingresa tu contraseña.")]
    public string Contrasena { get; set; } = "";
}

public sealed record LoginResponse(string Token, DateTime ExpiraUtc, int Id, string Nombre, string Correo, TipoUsuario TipoUsuario);