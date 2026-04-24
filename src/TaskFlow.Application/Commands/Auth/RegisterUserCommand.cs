using MediatR;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Commands.Auth;

public record RegisterUserCommand(string Username, string Email, string Password) : IRequest<AuthResponse>;

public class RegisterUserCommandHandler(
    IUserRepository users,
    IPasswordHasher hasher,
    IJwtService jwt) : IRequestHandler<RegisterUserCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterUserCommand cmd, CancellationToken ct)
    {
        if (await users.ExistsByEmailAsync(cmd.Email, ct))
            throw new InvalidOperationException("Email is already registered.");

        var hash = hasher.Hash(cmd.Password);
        var user = User.Create(cmd.Username, cmd.Email, hash);

        var refreshToken = jwt.GenerateRefreshToken();
        user.SetRefreshToken(refreshToken, DateTime.UtcNow.AddDays(7));

        await users.AddAsync(user, ct);

        return new AuthResponse(jwt.GenerateAccessToken(user), refreshToken, user.Username, user.Role.ToString());
    }
}
