using PetCare.Web.Models;

namespace PetCare.Web.Services;

public sealed class ServiceApiService(ApiClient api)
{
    public Task<ServiceResponse[]> List(int provider) =>
        api.Send<ServiceResponse[]>(HttpMethod.Get, $"Service/get/provider/{provider}");

    public Task<ServiceResponse> Get(int id) =>
        api.Send<ServiceResponse>(HttpMethod.Get, $"Service/get/{id}");

    public Task<string> Add(UpdateServiceRequest item) =>
        api.Send<string>(HttpMethod.Post, "Service/insert", item);

    public Task<string> Update(int id, UpdateServiceRequest item) =>
        api.Send<string>(HttpMethod.Put, $"Service/update/{id}", item);

    public Task<string> Activate(int id) =>
        api.Send<string>(HttpMethod.Patch, $"Service/activate/{id}");

    public Task<string> Deactivate(int id) =>
        api.Send<string>(HttpMethod.Patch, $"Service/deactivate/{id}");

    public Task<string> Delete(int id) =>
        api.Send<string>(HttpMethod.Delete, $"Service/delete/{id}");
}