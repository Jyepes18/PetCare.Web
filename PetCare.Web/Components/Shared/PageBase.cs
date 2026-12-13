using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using PetCare.Web.Services;

namespace PetCare.Web.Components.Shared;

public abstract class PageBase : ComponentBase
{
    [Inject] protected AuthenticationStateProvider Authentication { get; set; } = null!;
    protected bool Busy { get; private set; }
    protected string? Error { get; set; }
    protected string? Notice { get; set; }
    protected async Task<int> UserId()
    {
        var principal = (await Authentication.GetAuthenticationStateAsync()).User;
        if (principal.Identity?.IsAuthenticated == true && int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) && id > 0) return id;
        throw new ApiException("Inicia sesión para continuar.");
    }
    protected async Task Run(Func<Task> action)
    {
        if (Busy) return;
        Busy = true;
        Error = Notice = null;
        try { await action(); }
        catch (ApiException ex) { Error = ex.Message; }
        finally { Busy = false; }
    }
    protected static DateTime Now => TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "America/Bogota");
    protected static string Money(decimal amount) => amount.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("es-CO")) + " COP";
    protected static string Hour(TimeSpan time) => time.ToString(@"hh\:mm");
}