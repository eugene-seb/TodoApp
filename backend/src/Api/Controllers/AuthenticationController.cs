using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Application.DTOs.UserAccountDtos;
using Application.Queries.AuthenticationQueries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>
/// Controller that handles authentication endpoints: registration, login, and password management.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class AuthenticationController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    /// <summary>
    /// Registers a new user.
    /// </summary>
    /// <param name="registerDto">Registration data.</param>
    /// <returns>200 OK if successful, 400 Bad Request otherwise.</returns>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SignIn(
        [FromBody][Required] SignInDto signInDto,
        CancellationToken cancellationToken
        )
    {
        // Call the authentication service to register the user
        var userAuthenticatedDto = await _mediator
            .Send(
                request: new SignInQuery(signInDto),
                cancellationToken
            );

        // If registration succeeded, return success message
        if (userAuthenticatedDto is not null)
            return Ok(new
            {
                message = "User registered successfully",
                userAuthenticated = userAuthenticatedDto
            });

        // Otherwise, return error message
        return BadRequest(new { error = "User registration failed" });
    }

    /// <summary>
    /// Authenticate a user and return a JWT token.
    /// </summary>
    /// <param name="loginDto">Login credentials.</param>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UserAuthenticatedDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserAuthenticatedDto>> Login(
        [FromBody][Required] LogInDto loginDto,
        CancellationToken cancellationToken
        )
    {
        var userAuthenticatedDto = await _mediator
            .Send(
                    request: new LogInQuery(loginDto),
                    cancellationToken: cancellationToken
            );

        if (userAuthenticatedDto is null)
            return Unauthorized(new { error = "Invalid credentials" });

        return Ok(new
        {
            message = "User logged in successfully",
            userAuthenticated = userAuthenticatedDto
        });
    }

    /// <summary>
    /// Change the password for the currently authenticated user.
    /// </summary>
    /// <param name="dto">Current and new password values.</param>
    [HttpPost("change-password")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordDto dto,
        CancellationToken cancellationToken
        )
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _mediator
            .Send(
                request: new ChangePasswordQuery(userId, dto),
                cancellationToken: cancellationToken
            );

        if (result.Succeeded)
            return NoContent();

        // If user not found, surface NotFound for clarity
        if (result.Errors.Any(e => (e.Description ?? string.Empty).Contains("User not found", StringComparison.OrdinalIgnoreCase)))
            return NotFound(new { errors = result.Errors.Select(e => e.Description) });

        return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
    }
}
