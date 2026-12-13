using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using PetCare.Web.Services;

namespace PetCare.Web.Authentication;

public sealed class JwtSession(TokenStorageService storage, NavigationManager navigation) : AuthenticationStateProvider, IDisposable
{
    private AuthenticationState state = new(new ClaimsPrincipal(new ClaimsIdentity()));
    private string? current;
    private DateTimeOffset expires;
    private CancellationTokenSource? expiryTimer;

    public override Task<AuthenticationState> GetAuthenticationStateAsync() => Task.FromResult(state);

    public async Task<bool> RestoreAsync()
    {
        var token = await storage.ReadAsync();
        if (token is null) return true;
        var parsed = AccessToken.Read(token);
        if (parsed is null || parsed.Expires <= DateTimeOffset.UtcNow)
        {
            await storage.RemoveAsync(token);
            navigation.NavigateTo("/ingresar?sesion=expirada", forceLoad: true, replace: true);
            return false;
        }
        Activate(token, parsed);
        return true;
    }

    public async Task SignInAsync(string token)
    {
        var parsed = AccessToken.Read(token);
        if (parsed is null || parsed.Expires <= DateTimeOffset.UtcNow)
            throw new ApiException("La API devolvió una sesión inválida o expirada.");
        try { await storage.SaveAsync(token); }
        catch (Microsoft.JSInterop.JSException)
        {
            throw new ApiException("No se pudo guardar la sesión. Permite el almacenamiento del navegador.");
        }
        Activate(token, parsed);
    }

    private void Activate(string token, AccessToken parsed)
    {
        StopTimer();
        current = token;
        expires = parsed.Expires;
        state = new(parsed.User);
        NotifyAuthenticationStateChanged(Task.FromResult(state));
        expiryTimer = new();
        _ = WaitForExpiryAsync(token, expiryTimer.Token);
    }

    private async Task WaitForExpiryAsync(string token, CancellationToken cancellation)
    {
        try
        {
            while (expires > DateTimeOffset.UtcNow)
            {
                var remaining = expires - DateTimeOffset.UtcNow;
                await Task.Delay(TimeSpan.FromMilliseconds(Math.Clamp(remaining.TotalMilliseconds, 1, int.MaxValue)), cancellation);
            }
            if (!cancellation.IsCancellationRequested) await EndAsync(token, expired: true);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
        catch (Microsoft.JSInterop.JSDisconnectedException) { /* The next circuit checks expiry during restoration. */ }
    }

    internal async Task<string> TokenForRequestAsync()
    {
        var token = current;
        if (token is not null && await storage.ReadAsync() == token && current == token && expires > DateTimeOffset.UtcNow)
            return token;
        await EndAsync(token, expired: true);
        throw new ApiException("Inicia sesión para continuar.", 401);
    }

    public Task SignOutAsync() => EndAsync(current, expired: false);

    internal async Task EndAsync(string? expected, bool expired)
    {
        if (expected is null || current != expected) return;
        current = null;
        StopTimer();
        state = new(new ClaimsPrincipal(new ClaimsIdentity()));
        try { await storage.RemoveAsync(expected); }
        finally
        {
            NotifyAuthenticationStateChanged(Task.FromResult(state));
            navigation.NavigateTo(expired ? "/ingresar?sesion=expirada" : "/ingresar", forceLoad: true, replace: true);
        }
    }

    private void StopTimer()
    {
        expiryTimer?.Cancel();
        expiryTimer?.Dispose();
        expiryTimer = null;
    }

    public void Dispose() => StopTimer();
}