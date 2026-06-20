using FluentAssertions;
using Users.Application;
using Users.Infrastructure;

namespace Users.Tests.integration;

public class UserServiceIntegrationTests
{
    private readonly IUserService _service;

    public UserServiceIntegrationTests()
    {
        var repository = new InMemoryUserRepository();
        _service = new UserService(repository);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void Should_Create_And_Retrieve_User_By_Id()
    {
        var request = new UserRequestDto("João Silva", 30, "12345678909");

        var created = _service.Create(request);
        var found = _service.GetById(created.Id);

        found.Should().NotBeNull();
        found!.Id.Should().Be(created.Id);
        found.Name.Should().Be("João Silva");
        found.Cpf.Should().Be("123.456.789-09");
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void Should_Return_Null_For_Nonexistent_User()
    {
        var found = _service.GetById(Guid.NewGuid());

        found.Should().BeNull();
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void Should_List_All_Created_Users()
    {
        _service.Create(new UserRequestDto("João Silva", 30, "12345678909"));
        _service.Create(new UserRequestDto("Maria Souza", 25, "98765432100"));

        var all = _service.GetAll();

        all.Should().HaveCount(2);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void Should_Throw_DomainException_For_Invalid_Cpf_And_Not_Persist()
    {
        var act = () => _service.Create(new UserRequestDto("João Silva", 30, "11111111111"));

        act.Should().Throw<Shared.DomainException>();
        _service.GetAll().Should().BeEmpty();
    }
}