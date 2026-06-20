using Users.Domain;

namespace Users.Application;

public record UserResponseDto(Guid Id, string Name, int Age, string Cpf)
{
    public static UserResponseDto From(User user) =>
        new(user.Id, user.Name, user.Age, user.Cpf.ToString());
}