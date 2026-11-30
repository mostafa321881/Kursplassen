using Kursplassen.Api.Models;

namespace Kursplassen.Api.Services;

public interface ITokenService
{
    Task<string> GenerateTokenAsync(ApplicationUser user);
}