using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Kursplassen.Api.Constants;
using Kursplassen.Api.DTOs;
using Kursplassen.Api.Models;
using Kursplassen.Api.Services;

namespace Kursplassen.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        ITokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto registerDto)
    {
        var user = new ApplicationUser
        {
            FirstName = registerDto.FirstName.Trim(),
            LastName = registerDto.LastName.Trim(),
            Email = registerDto.Email.Trim(),
            UserName = registerDto.Email.Trim()
        };

        var result = await _userManager.CreateAsync(
            user, registerDto.Password);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        // Assign the default Participant role.
        var roleResult = await _userManager.AddToRoleAsync(
            user, UserRoles.Participant);

        if (!roleResult.Succeeded)
        {
            // Remove the incomplete account.
            var deleteResult = await _userManager.DeleteAsync(user);

            if (!deleteResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Failed to remove incomplete user account.");
            }

            throw new InvalidOperationException(
                "Failed to assign the default user role.");
        }

        return StatusCode(StatusCodes.Status201Created, new
        {
            Message = "User registered successfully.",
            Role = UserRoles.Participant
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto loginDto)
    {
        var user = await _userManager.FindByEmailAsync(
            loginDto.Email.Trim());

        if (user == null)
        {
            return Unauthorized(new
            {
                Message = "Invalid email or password."
            });
        }

        var isPasswordValid = await _userManager.CheckPasswordAsync(
            user, loginDto.Password);

        if (!isPasswordValid)
        {
            return Unauthorized(new
            {
                Message = "Invalid email or password."
            });
        }

        // Generate a JWT access token.
        var token = await _tokenService.GenerateTokenAsync(user);

        return Ok(new
        {
            Message = "Login successful.",
            Token = token
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return Unauthorized(new
            {
                Message = "User not found."
            });
        }

        var roles = await _userManager.GetRolesAsync(user);

        return Ok(new
        {
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email,
            Roles = roles
        });
    }
}