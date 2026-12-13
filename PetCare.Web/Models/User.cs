using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;


namespace PetCare.Web.Models;

public class User
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    [EmailAddress]
    public required string Correo { get; set; }
    public required string Contrasena { get; set; }
    public TipoUsuario TipoUsuario { get; set; }
    public bool Activo { get; set; } = true;
    [JsonIgnore] public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    [JsonIgnore]
    public DateTime? FechaActualizacion { get; set; } = null;
}
