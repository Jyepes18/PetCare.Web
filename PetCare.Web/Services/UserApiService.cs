using PetCare.Web.Models;

namespace PetCare.Web.Services;

public sealed class UserApiService(ApiClient api)
{
    public Task<string> Register(User user) =>
        api.Send<string>(HttpMethod.Post, "User/insert", user, anonymous: true);

    public Task<UserResponse> Get() =>
        api.Send<UserResponse>(HttpMethod.Get, "User/me");

    public Task<string> Update(UpdateUserRequest user) =>
        api.Send<string>(HttpMethod.Put, "User/update", user);
}