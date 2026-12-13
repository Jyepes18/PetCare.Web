namespace PetCare.Web.Models;

public class UpdateAvailabilityRequest
{
    public DiaSemana DiaSemana { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
}