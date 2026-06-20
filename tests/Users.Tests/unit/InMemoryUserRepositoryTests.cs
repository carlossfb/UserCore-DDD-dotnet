using FluentAssertions;
using Users.Domain;
using Users.Infrastructure;

namespace Users.Tests.unit;

public class InMemoryUserRepositoryTests
{
    [Fact]
    public void Should_Add_And_Get_User_By_Id()
    {
        var repository = new InMemoryUserRepository();
        var user = User.Create("João Silva", 30, "12345678909");

        repository.Add(user);
        var result = repository.GetById(user.Id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(user.Id);
        result.Name.Should().Be("João Silva");
    }

    [Fact]
    public void Should_Return_Null_When_User_Not_Found()
    {
        var repository = new InMemoryUserRepository();

        var result = repository.GetById(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public void Should_Return_All_Users()
    {
        var repository = new InMemoryUserRepository();
        var user1 = User.Create("João Silva", 30, "12345678909");
        var user2 = User.Create("Maria Souza", 25, "98765432100");

        repository.Add(user1);
        repository.Add(user2);

        var result = repository.GetAll();

        result.Should().HaveCount(2);
        result.Should().Contain(u => u.Id == user1.Id);
        result.Should().Contain(u => u.Id == user2.Id);
    }

    [Fact]
    public void Should_Return_Empty_When_No_Users_Added()
    {
        var repository = new InMemoryUserRepository();

        var result = repository.GetAll();

        result.Should().BeEmpty();
    }
}