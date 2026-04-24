using MediatR;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Commands.Auth;

public record LoginUserCommand(string Email, string Password) : IRequest<AuthResponse>;

public class LoginUserCommandHandler(
    IUserRepository users,
    IPasswordHasher hasher,
    IJwtService jwt) : IRequestHandler<LoginUserCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginUserCommand cmd, CancellationToken ct)
    {
        var user = await users.GetByEmailAsync(cmd.Email, ct)
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        if (!hasher.Verify(cmd.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        var refreshToken = jwt.GenerateRefreshToken();
        user.SetRefreshToken(refreshToken, DateTime.UtcNow.AddDays(7));
        await users.UpdateAsync(user, ct);

        return new AuthResponse(jwt.GenerateAccessToken(user), refreshToken, user.Username, user.Role.ToString());
    }
}
