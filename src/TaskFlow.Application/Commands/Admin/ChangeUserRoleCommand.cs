using MediatR;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Commands.Admin;

public record ChangeUserRoleCommand(Guid UserId, string Role) : IRequest<UserDto>;

public class ChangeUserRoleCommandHandler(IUserRepository users) : IRequestHandler<ChangeUserRoleCommand, UserDto>
{
    public async Task<UserDto> Handle(ChangeUserRoleCommand cmd, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(cmd.UserId, ct)
            ?? throw new InvalidOperationException($"User '{cmd.UserId}' not found.");

        var role = Enum.Parse<UserRole>(cmd.Role, ignoreCase: true);
        user.ChangeRole(role);
        await users.UpdateAsync(user, ct);
        return user.ToDto();
    }
}
