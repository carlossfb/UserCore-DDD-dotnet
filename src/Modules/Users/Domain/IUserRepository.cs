namespace Users.Domain;

public interface IUserRepository
{
    void Add(User user);
    User? GetById(Guid id);
    IEnumerable<User> GetAll();
}