using System;
using Application.DTOs.UserAccountDtos;
using MediatR;

namespace Application.Queries.AuthenticationQueries;

public class SignInQuery(string userId, UserSignInDto userSignInDto) : IRequest<UserAuthenticatedDto>
{
    public string UserId { get; } = userId;

    public UserSignInDto UserSignInDto { get; } = userSignInDto;
}
