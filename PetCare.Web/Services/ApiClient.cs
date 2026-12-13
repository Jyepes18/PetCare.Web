using System.Text.Json;
using System.Net.Http.Headers;
using PetCare.Web.Authentication;

namespace PetCare.Web.Services;

public sealed class ApiException(string message, int status = 0) : Exception(message)
{
    public int Status { get; } = status;
}

public sealed class ApiClient(IHttpClientFactory clients, JwtSession session)
{
    private sealed record Result<T>(T? Value, bool IsSuccess, string? Error, int StatusCode);

    internal async Task<T> Send<T>(HttpMethod method, string route, object? body = null, bool anonymous = false)
    {
        try
        {
            using var client = clients.CreateClient("PetCare");
            var destination = new Uri(client.BaseAddress!, route);
            if (!client.BaseAddress!.IsBaseOf(destination))
                throw new InvalidOperationException("Destino externo a PetCare.Api.");
            using var request = new HttpRequestMessage(method, destination);
            string? token = null;
            if (!anonymous)
            {
                token = await session.TokenForRequestAsync();
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            if (body is not null) request.Content = JsonContent.Create(body);
            using var response = await client.SendAsync(request);
            int status = (int)response.StatusCode;
            if (status == 401 && token is not null) await session.EndAsync(token, expired: true);
            if (status >= 500) throw new ApiException("PetCare no pudo procesar la solicitud. Intenta nuevamente.", status);
            if (!response.IsSuccessStatusCode)
            {
                string message = status switch
                {
                    400 => "Revisa los datos ingresados.",
                    401 => "Esta operación requiere autorización de la API.",
                    403 => "No tienes permiso para esta operación.",
                    404 => "No se encontró el registro solicitado.",
                    409 => "El registro cambió. Actualiza los datos.",
                    _ => "La API rechazó la solicitud."
                };
                if (response.Content.Headers.ContentLength != 0 && response.Content.Headers.ContentType?.MediaType?.Contains("json") == true)
                {
                    using var json = JsonDocument.Parse(await response.Content.ReadAsStreamAsync());
                    if (json.RootElement.ValueKind == JsonValueKind.Object && json.RootElement.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.String)
                        message = error.GetString() ?? message;
                }
                throw new ApiException(message, status);
            }
            var result = await response.Content.ReadFromJsonAsync<Result<T>>();
            if (result is not { IsSuccess: true, Value: not null } || result.StatusCode != status)
                throw new ApiException("La API devolvió una respuesta inesperada.");
            return result.Value;
        }
        catch (HttpRequestException) { throw new ApiException("No se pudo conectar con PetCare. Verifica la conexión e inténtalo de nuevo."); }
        catch (TaskCanceledException) { throw new ApiException("La solicitud superó el tiempo de espera. Consulta tus datos antes de repetirla."); }
        catch (JsonException) { throw new ApiException("No se pudo interpretar la respuesta de PetCare."); }
    }
}