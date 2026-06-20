using FluentAssertions;
using System.Net;
using System.Text;
using System.Text.Json;
using Users.Application;

namespace Users.Tests;

public class ApiTests : IDisposable
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "http://localhost:7071";

    public ApiTests()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri(BaseUrl) };
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task Should_Create_User_E2E()
    {
        var request = new UserRequestDto("João Silva", 30, "12345678909");
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("/api/users", content);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseContent = await response.Content.ReadAsStringAsync();
        var userResponse = JsonSerializer.Deserialize<UserResponseDto>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        userResponse.Should().NotBeNull();
        userResponse!.Name.Should().Be("João Silva");
        userResponse.Age.Should().Be(30);
        userResponse.Cpf.Should().Be("123.456.789-09");
        userResponse.Id.Should().NotBeEmpty();
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task Should_Return_BadRequest_For_Invalid_Data_E2E()
    {
        var request = new UserRequestDto("", -1, "invalid-cpf");
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("/api/users", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task Should_Return_BadRequest_For_Invalid_CPF_E2E()
    {
        var request = new UserRequestDto("João Silva", 30, "11111111111");
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("/api/users", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task Should_Handle_Empty_Request_Body_E2E()
    {
        var content = new StringContent("", Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("/api/users", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task Should_Get_User_By_Id_E2E()
    {
        var createRequest = new UserRequestDto("João Silva", 30, "12345678909");
        var createJson = JsonSerializer.Serialize(createRequest);
        var createContent = new StringContent(createJson, Encoding.UTF8, "application/json");

        var createResponse = await _httpClient.PostAsync("/api/users", createContent);
        var createdUser = JsonSerializer.Deserialize<UserResponseDto>(
            await createResponse.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var response = await _httpClient.GetAsync($"/api/users/{createdUser!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var user = JsonSerializer.Deserialize<UserResponseDto>(
            await response.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        user!.Id.Should().Be(createdUser.Id);
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task Should_Return_NotFound_For_Nonexistent_User_E2E()
    {
        var response = await _httpClient.GetAsync($"/api/users/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task Should_List_All_Users_E2E()
    {
        var response = await _httpClient.GetAsync("/api/users");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var users = JsonSerializer.Deserialize<List<UserResponseDto>>(
            await response.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        users.Should().NotBeNull();
    }
}