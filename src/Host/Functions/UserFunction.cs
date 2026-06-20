using Microsoft.Azure.Functions.Worker;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Users.Application;

namespace UserCore.Host.Functions;

public class UserFunction
{
    private readonly ILogger<UserFunction> _logger;
    private readonly IUserService _userService;

    public UserFunction(ILogger<UserFunction> logger, IUserService userService)
    {
        _logger = logger;
        _userService = userService;
    }

    [Function("CreateUser")]
    public async Task<IActionResult> CreateUser(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "users")] HttpRequest req)
    {
        var body = await new StreamReader(req.Body).ReadToEndAsync();

        if (string.IsNullOrEmpty(body))
            return new BadRequestObjectResult(new { code = 400, message = "Request body cannot be empty" });

        var request = JsonSerializer.Deserialize<UserRequestDto>(body);

        if (request == null)
            return new BadRequestObjectResult(new { code = 400, message = "Invalid request body" });

        var result = _userService.Create(request);
        return new OkObjectResult(result);
    }
    [Function("GetUserById")]
    public IActionResult GetById(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "users/{id:guid}")] HttpRequest req,
        Guid id)
    {
        var user = _userService.GetById(id);

        if (user is null)
            return new NotFoundObjectResult(new { code = 404, message = "User not found" });

        return new OkObjectResult(user);
    }

    [Function("GetAllUsers")]
    public IActionResult GetAll(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "users")] HttpRequest req)
    {
        var users = _userService.GetAll();
        return new OkObjectResult(users);
    }
}