using System;
using Application.DTOs.UserAccountDtos;
using MediatR;

namespace Application.Queries.AuthenticationQueries;

public class LogInQuery(string userId, UserLogInDto userLogInDto) : IRequest<UserAuthenticatedDto>
{
    public string UserId { get; } = userId;

    public UserLogInDto UserLogInDto { get; } = userLogInDto;
}
