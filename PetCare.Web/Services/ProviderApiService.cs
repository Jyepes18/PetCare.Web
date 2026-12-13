using PetCare.Web.Models;

namespace PetCare.Web.Services;

public sealed class ProviderApiService(ApiClient api)
{
    public Task<Provider[]> Search(int? category, string name) =>
        api.Send<Provider[]>(HttpMethod.Get, $"Provider/get?active=true&categoryId={category}&businessName={Uri.EscapeDataString(name)}", anonymous: true);

    public Task<Provider> Get(int id) =>
        api.Send<Provider>(HttpMethod.Get, $"Provider/get/{id}", anonymous: true);

    public Task<Provider> Owned() =>
        api.Send<Provider>(HttpMethod.Get, "Provider/me");

    public Task<string> Add(Provider item) =>
        api.Send<string>(HttpMethod.Post, "Provider/insert", item);

    public Task<string> Update(Provider item) =>
        api.Send<string>(HttpMethod.Put, $"Provider/update/{item.Id}", item);
}