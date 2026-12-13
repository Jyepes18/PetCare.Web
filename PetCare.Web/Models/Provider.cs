using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PetCare.Web.Models;

public class Provider
{
    public int Id { get; set; }


    public int CategoriaId { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(150, ErrorMessage = "Se permiten hasta {1} caracteres.")]
    public string NombreNegocio { get; set; } = string.Empty;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(20, ErrorMessage = "Se permiten hasta {1} caracteres.")]
    public string Telefono { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "Se permiten hasta {1} caracteres.")]
    public string? Direccion { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Descripcion { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    [JsonIgnore]
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public DateTime? FechaActualizacion { get; set; }

    public string? NombreCategoria { get; set; }

    public string? NombreUsuario { get; set; }
}
