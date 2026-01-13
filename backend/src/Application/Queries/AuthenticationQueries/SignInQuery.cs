using Application.DTOs.UserAccountDtos;
using MediatR;

namespace Application.Queries.AuthenticationQueries;

public class SignInQuery(SignInDto signInDto) : IRequest<UserAuthenticatedDto>
{
    public SignInDto SignInDto { get; } = signInDto;
}
