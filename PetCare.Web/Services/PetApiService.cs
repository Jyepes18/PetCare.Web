using PetCare.Web.Models;

namespace PetCare.Web.Services;

public sealed class PetApiService(ApiClient api)
{
    public Task<Pet[]> List() =>
        api.Send<Pet[]>(HttpMethod.Get, "Pet/get");

    public Task<Pet> Get(int id) =>
        api.Send<Pet>(HttpMethod.Get, $"Pet/get/{id}");

    public Task<string> Add(Pet item) =>
        api.Send<string>(HttpMethod.Post, "Pet/insert", item);

    public Task<string> Update(Pet item) =>
        api.Send<string>(HttpMethod.Put, $"Pet/update/{item.Id}", item);

    public Task<string> Activate(int id) =>
        api.Send<string>(HttpMethod.Patch, $"Pet/activate/{id}");

    public Task<string> Deactivate(int id) =>
        api.Send<string>(HttpMethod.Patch, $"Pet/deactivate/{id}");

    public Task<string> Delete(int id) =>
        api.Send<string>(HttpMethod.Delete, $"Pet/delete/{id}");
}