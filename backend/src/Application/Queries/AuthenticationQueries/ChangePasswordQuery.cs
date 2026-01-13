using Application.DTOs.UserAccountDtos;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Queries.AuthenticationQueries;

public class ChangePasswordQuery(
    string userId,
    ChangePasswordDto userChangePasswordDto)
    : IRequest<IdentityResult>
{
    public string UserId { get; } = userId;
    public ChangePasswordDto? UserChangePasswordDto { get; } = userChangePasswordDto;
}
