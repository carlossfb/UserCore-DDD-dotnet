using Users.Domain;

namespace Users.Infrastructure;

public class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<Guid, User> _users = new();

    public void Add(User user) => _users[user.Id] = user;

    public User? GetById(Guid id) => _users.TryGetValue(id, out var user) ? user : null;

    public IEnumerable<User> GetAll() => _users.Values;
}