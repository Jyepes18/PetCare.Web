using PetCare.Web.Models;

namespace PetCare.Web.Services;

public sealed class AvailabilityApiService(ApiClient api)
{
    public Task<AvailabilityResponse[]> List(int provider) =>
        api.Send<AvailabilityResponse[]>(HttpMethod.Get, $"Availability/get/provider/{provider}");

    public Task<AvailableSlotResponse[]> Slots(int provider, int service, DateTime date) =>
        api.Send<AvailableSlotResponse[]>(HttpMethod.Get, $"Availability/slots/provider/{provider}/service/{service}?fecha={date:yyyy-MM-dd}");

    public Task<string> Add(UpdateAvailabilityRequest item) =>
        api.Send<string>(HttpMethod.Post, "Availability/insert", item);

    public Task<string> Update(int id, UpdateAvailabilityRequest item) =>
        api.Send<string>(HttpMethod.Put, $"Availability/update/{id}", item);

    public Task<string> Activate(int id) =>
        api.Send<string>(HttpMethod.Patch, $"Availability/activate/{id}");

    public Task<string> Deactivate(int id) =>
        api.Send<string>(HttpMethod.Patch, $"Availability/deactivate/{id}");

    public Task<string> Delete(int id) =>
        api.Send<string>(HttpMethod.Delete, $"Availability/delete/{id}");
}