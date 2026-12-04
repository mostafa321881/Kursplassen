using Kursplassen.Api.DTOs;

namespace Kursplassen.Api.Services;

public interface IRegistrationService
{
    Task<RegistrationDto> RegisterAsync(
        Guid courseId,
        string participantUserId);

    Task<List<RegistrationDto>> GetMyRegistrationsAsync(
        string participantUserId);

    Task<bool> CancelAsync(
        Guid registrationId,
        string participantUserId);
}