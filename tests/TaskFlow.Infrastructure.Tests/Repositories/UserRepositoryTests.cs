using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Persistence;
using TaskFlow.Infrastructure.Persistence.Repositories;

namespace TaskFlow.Infrastructure.Tests.Repositories;

public class UserRepositoryTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly UserRepository _repo;

    public UserRepositoryTests()
    {
        var opts = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(opts);
        _repo = new UserRepository(_db);
    }

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task AddAsync_ThenGetByEmail_ReturnsUser()
    {
        var user = User.Create("alice", "alice@test.com", "hash");
        await _repo.AddAsync(user);

        var found = await _repo.GetByEmailAsync("alice@test.com");
        found.Should().NotBeNull();
        found!.Username.Should().Be("alice");
    }

    [Fact]
    public async Task GetByEmailAsync_EmailIsCaseInsensitive()
    {
        var user = User.Create("alice", "alice@test.com", "hash");
        await _repo.AddAsync(user);

        var found = await _repo.GetByEmailAsync("ALICE@TEST.COM");
        found.Should().NotBeNull();
    }

    [Fact]
    public async Task GetByEmailAsync_NonExistent_ReturnsNull()
    {
        var result = await _repo.GetByEmailAsync("notfound@test.com");
        result.Should().BeNull();
    }

    [Fact]
    public async Task ExistsByEmailAsync_ExistingEmail_ReturnsTrue()
    {
        var user = User.Create("bob", "bob@test.com", "hash");
        await _repo.AddAsync(user);

        var exists = await _repo.ExistsByEmailAsync("bob@test.com");
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task ExistsByEmailAsync_MissingEmail_ReturnsFalse()
    {
        var exists = await _repo.ExistsByEmailAsync("missing@test.com");
        exists.Should().BeFalse();
    }

    [Fact]
    public async Task GetByRefreshTokenAsync_ValidToken_ReturnsUser()
    {
        var user = User.Create("alice", "alice@test.com", "hash");
        user.SetRefreshToken("mytoken123", DateTime.UtcNow.AddDays(7));
        await _repo.AddAsync(user);

        var found = await _repo.GetByRefreshTokenAsync("mytoken123");
        found.Should().NotBeNull();
        found!.Username.Should().Be("alice");
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllUsers()
    {
        await _repo.AddAsync(User.Create("alice", "alice@test.com", "hash"));
        await _repo.AddAsync(User.Create("bob", "bob@test.com", "hash"));

        var all = await _repo.GetAllAsync();
        all.Should().HaveCount(2);
    }

    [Fact]
    public async Task UpdateAsync_PersistsRoleChange()
    {
        var user = User.Create("alice", "alice@test.com", "hash");
        await _repo.AddAsync(user);
        user.ChangeRole(UserRole.Admin);
        await _repo.UpdateAsync(user);

        var found = await _repo.GetByIdAsync(user.Id);
        found!.Role.Should().Be(UserRole.Admin);
    }
}
