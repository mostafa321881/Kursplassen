using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Kursplassen.Api.Constants;
using Kursplassen.Api.DTOs;
using Kursplassen.Api.Services;

namespace Kursplassen.Api.Controllers;

[ApiController]
[Route("api/registrations")]
[Authorize(Roles = UserRoles.Participant)]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(
        IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpPost("/api/courses/{courseId:guid}/registrations")]
    [ProducesResponseType(typeof(RegistrationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegistrationDto>> Register(
        Guid courseId)
    {
        var participantUserId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(participantUserId))
            return Unauthorized();

        var registration =
            await _registrationService.RegisterAsync(
                courseId, participantUserId);

        return StatusCode(
            StatusCodes.Status201Created,
            registration);
    }

    [HttpGet("mine")]
    [ProducesResponseType(typeof(List<RegistrationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<RegistrationDto>>> GetMyRegistrations()
    {
        var participantUserId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(participantUserId))
            return Unauthorized();

        var registrations =
            await _registrationService.GetMyRegistrationsAsync(
                participantUserId);

        return Ok(registrations);
    }

    [HttpDelete("{registrationId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelRegistration(
        Guid registrationId)
    {
        var participantUserId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(participantUserId))
            return Unauthorized();

        var cancelled =
            await _registrationService.CancelAsync(
                registrationId, participantUserId);

        if (!cancelled)
            return NotFound();

        return NoContent();
    }
}