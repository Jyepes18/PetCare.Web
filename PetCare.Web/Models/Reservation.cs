using System.ComponentModel.DataAnnotations;

namespace PetCare.Web.Models;

public class Reservation
{
    [Range(1, int.MaxValue)]
    public int MascotaId { get; set; }

    [Range(1, int.MaxValue)]
    public int PrestadorId { get; set; }

    [Range(1, int.MaxValue)]
    public int ServicioId { get; set; }

    public DateTime Fecha { get; set; }

    public TimeSpan HoraInicio { get; set; }

    public string? Observaciones { get; set; }
}