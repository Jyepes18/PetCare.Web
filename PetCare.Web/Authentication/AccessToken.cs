using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using PetCare.Web.Models;

namespace PetCare.Web.Authentication;

// Reads the API's claims for display. The API verifies the signature on protected requests.
internal sealed record AccessToken(ClaimsPrincipal User, DateTimeOffset Expires)
{
    public static AccessToken? Read(string? token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        try
        {
            var parts = token.Split('.');
            if (parts.Length != 3 || parts.Any(string.IsNullOrEmpty)) return null;
            using var header = JsonDocument.Parse(WebEncoders.Base64UrlDecode(parts[0]));
            if (header.RootElement.GetProperty("alg").GetString() != "HS256" ||
                WebEncoders.Base64UrlDecode(parts[2]).Length != 32) return null;
            using var payload = JsonDocument.Parse(WebEncoders.Base64UrlDecode(parts[1]));
            var root = payload.RootElement;
            var identity = new ClaimsIdentity("PetCare");
            foreach (var key in new[] { ClaimTypes.NameIdentifier, ClaimTypes.Name, ClaimTypes.Email, ClaimTypes.Role, "TipoUsuario" })
            {
                var value = root.GetProperty(key).GetString();
                if (string.IsNullOrWhiteSpace(value)) return null;
                identity.AddClaim(new Claim(key, value));
            }
            if (!int.TryParse(identity.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) || id <= 0 ||
                !int.TryParse(identity.FindFirst("TipoUsuario")?.Value, out var type) ||
                !Enum.IsDefined((TipoUsuario)type) || identity.FindFirst(ClaimTypes.Role)?.Value != ((TipoUsuario)type).ToString()) return null;
            var exp = root.GetProperty("exp").GetInt64();
            identity.AddClaim(new Claim("exp", exp.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            return new(new ClaimsPrincipal(identity), DateTimeOffset.FromUnixTimeSeconds(exp));
        }
        catch (Exception ex) when (ex is JsonException or FormatException or KeyNotFoundException or ArgumentException or InvalidOperationException or OverflowException)
        {
            return null;
        }
    }
}