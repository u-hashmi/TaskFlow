using MediatR;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Commands.Auth;

public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResponse>;

public class RefreshTokenCommandHandler(
    IUserRepository users,
    IJwtService jwt) : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RefreshTokenCommand cmd, CancellationToken ct)
    {
        var user = await users.GetByRefreshTokenAsync(cmd.RefreshToken, ct)
            ?? throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        if (!user.IsRefreshTokenValid(cmd.RefreshToken))
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        var newRefresh = jwt.GenerateRefreshToken();
        user.SetRefreshToken(newRefresh, DateTime.UtcNow.AddDays(7));
        await users.UpdateAsync(user, ct);

        return new AuthResponse(jwt.GenerateAccessToken(user), newRefresh, user.Username, user.Role.ToString());
    }
}
