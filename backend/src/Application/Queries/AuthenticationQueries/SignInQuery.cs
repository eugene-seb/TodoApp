using Application.DTOs.UserAccountDtos;
using MediatR;

namespace Application.Queries.AuthenticationQueries;

public class SignInQuery(SignInDto userSignInDto) : IRequest<UserAuthenticatedDto>
{
    public SignInDto UserSignInDto { get; } = userSignInDto;
}
