using PetCare.Web.Models;

namespace PetCare.Web.Services;

public sealed class ReviewApiService(ApiClient api)
{
    public Task<ReviewResponse[]> List(int provider) =>
        api.Send<ReviewResponse[]>(HttpMethod.Get, $"Review/get/provider/{provider}", anonymous: true);

    public Task<ProviderRatingResponse> Rating(int provider) =>
        api.Send<ProviderRatingResponse>(HttpMethod.Get, $"Review/average/provider/{provider}", anonymous: true);

    public Task<ReviewResponse> ForReservation(int id) =>
        api.Send<ReviewResponse>(HttpMethod.Get, $"Review/get/reservation/{id}");

    public Task<string> Add(Review item) =>
        api.Send<string>(HttpMethod.Post, "Review/insert", item);

    public Task<string> Update(int id, Review item) =>
        api.Send<string>(HttpMethod.Put, $"Review/update/{id}", new { item.Puntuacion, item.Comentario });

    public Task<string> Delete(int id) =>
        api.Send<string>(HttpMethod.Delete, $"Review/delete/{id}");
}