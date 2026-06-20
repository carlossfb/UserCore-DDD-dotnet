using Users.Domain;

namespace Users.Application;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public UserResponseDto Create(UserRequestDto request)
    {
        var user = User.Create(request.Name, request.Age, request.Cpf);
        _repository.Add(user);
        return UserResponseDto.From(user);
    }

    public UserResponseDto? GetById(Guid id)
    {
        var user = _repository.GetById(id);
        return user is null ? null : UserResponseDto.From(user);
    }

    public IEnumerable<UserResponseDto> GetAll() =>
        _repository.GetAll().Select(UserResponseDto.From);
}