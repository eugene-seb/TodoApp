using System;
using Application.DTOs.UserAccountDtos;
using MediatR;

namespace Application.Queries.AuthenticationQueries;

public class ChangePasswordQuery(
    string userId,
    UserChangePasswordDto userChangePasswordDto)
    : IRequest<UserAuthenticatedDto>
{
    public string UserId { get; } = userId;
    public UserChangePasswordDto? UserChangePasswordDto { get; } = userChangePasswordDto;
}
