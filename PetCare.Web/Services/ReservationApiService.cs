using PetCare.Web.Models;

namespace PetCare.Web.Services;

public sealed class ReservationApiService(ApiClient api)
{
    public Task<ReservationResponse[]> Client() =>
        api.Send<ReservationResponse[]>(HttpMethod.Get, "Reservation/get/client");

    public Task<ReservationResponse[]> Provider() =>
        api.Send<ReservationResponse[]>(HttpMethod.Get, "Reservation/get/provider");

    public Task<ReservationResponse> Get(int id) =>
        api.Send<ReservationResponse>(HttpMethod.Get, $"Reservation/get/{id}");

    public Task<string> Add(Reservation item) =>
        api.Send<string>(HttpMethod.Post, "Reservation/insert", item);

    public Task<string> Cancel(int id, string reason) =>
        api.Send<string>(HttpMethod.Patch, $"Reservation/cancel/{id}", new { MotivoCancelacion = reason });

    public Task<string> Confirm(int id) =>
        api.Send<string>(HttpMethod.Patch, $"Reservation/confirm/{id}");

    public Task<string> Reject(int id) =>
        api.Send<string>(HttpMethod.Patch, $"Reservation/reject/{id}");

    public Task<string> Complete(int id) =>
        api.Send<string>(HttpMethod.Patch, $"Reservation/complete/{id}");
}