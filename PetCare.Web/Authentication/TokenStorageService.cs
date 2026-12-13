using Microsoft.JSInterop;

namespace PetCare.Web.Authentication;

public sealed class TokenStorageService(IJSRuntime js)
{
    public ValueTask<string?> ReadAsync() => js.InvokeAsync<string?>("petcareSession.read");
    public ValueTask SaveAsync(string token) => js.InvokeVoidAsync("petcareSession.save", token);
    public ValueTask RemoveAsync(string expected) => js.InvokeVoidAsync("petcareSession.remove", expected);
}