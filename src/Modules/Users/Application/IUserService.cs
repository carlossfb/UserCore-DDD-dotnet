namespace Users.Application;

public interface IUserService
{
    UserResponseDto Create(UserRequestDto request);
    UserResponseDto? GetById(Guid id);
    IEnumerable<UserResponseDto> GetAll();
}