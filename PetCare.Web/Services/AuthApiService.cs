using PetCare.Web.Models;

namespace PetCare.Web.Services;

public sealed class AuthApiService(ApiClient api)
{
    public Task<LoginResponse> Login(LoginRequest request) =>
        api.Send<LoginResponse>(HttpMethod.Post, "Auth/login", request, anonymous: true);
}