using System.Globalization;
using Microsoft.AspNetCore.Components.Authorization;
using PetCare.Web.Authentication;
using PetCare.Web.Components;
using PetCare.Web.Services;

var builder = WebApplication.CreateBuilder(args);
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("es-CO");
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.DefaultThreadCurrentCulture;
var url = builder.Configuration["ApiSettings:BaseUrl"];
if (!Uri.TryCreate(url?.TrimEnd('/') + "/", UriKind.Absolute, out var address) || address.Scheme != Uri.UriSchemeHttps)
    throw new InvalidOperationException("Configura ApiSettings:BaseUrl con la dirección HTTPS de PetCare.Api.");
builder.Services.AddHttpClient("PetCare", client =>
{
    client.BaseAddress = address;
    client.Timeout = TimeSpan.FromSeconds(20);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { UseCookies = false, AllowAutoRedirect = false });
builder.Services.AddScoped<ApiClient>();
builder.Services.AddScoped<UserApiService>();
builder.Services.AddScoped<CategoryApiService>();
builder.Services.AddScoped<ProviderApiService>();
builder.Services.AddScoped<PetApiService>();
builder.Services.AddScoped<ServiceApiService>();
builder.Services.AddScoped<AvailabilityApiService>();
builder.Services.AddScoped<ReservationApiService>();
builder.Services.AddScoped<ReviewApiService>();
builder.Services.AddScoped<AuthApiService>();
builder.Services.AddScoped<TokenStorageService>();
builder.Services.AddScoped<JwtSession>();
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddScoped<AuthenticationStateProvider>(services => services.GetRequiredService<JwtSession>());

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found");
app.UseHttpsRedirection();
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();
// The initial document contains only the interactive shell. The router authorizes pages after localStorage is available.
app.MapRazorComponents<App>().AddInteractiveServerRenderMode().AllowAnonymous();
app.Run();
