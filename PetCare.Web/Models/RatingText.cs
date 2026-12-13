namespace PetCare.Web.Models;
public static class RatingText
{
    public static string Format(ProviderRatingResponse rating) => rating.TotalCalificaciones == 0
        ? "Sin calificaciones" : $"★ {rating.Promedio:N1} · {rating.TotalCalificaciones} opiniones";
}