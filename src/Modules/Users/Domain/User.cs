using Shared;

namespace Users.Domain;

public class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public int Age { get; private set; }
    public Cpf Cpf { get; private set; }

    private User(string name, int age, string cpf)
    {
        Id = Guid.NewGuid();
        Name = name;
        Age = age;
        Cpf = new Cpf(cpf);
    }

    public static User Create(string name, int age, string cpf)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name is required");

        if (int.IsNegative(age))
            throw new DomainException("Age cannot be negative");

        return new User(name, age, cpf);
    }
}