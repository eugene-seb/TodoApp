using Application.DTOs.UserAccountDtos;
using MediatR;

namespace Application.Queries.AuthenticationQueries;

public class LogInQuery(LogInDto userLogInDto) : IRequest<UserAuthenticatedDto>
{
    public LogInDto UserLogInDto { get; } = userLogInDto;
}
