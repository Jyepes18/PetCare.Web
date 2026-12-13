using PetCare.Web.Models;

namespace PetCare.Web.Services;

public sealed class CategoryApiService(ApiClient api)
{
    public Task<Category[]> Active() =>
        api.Send<Category[]>(HttpMethod.Get, "Category/get?active=true", anonymous: true);
}