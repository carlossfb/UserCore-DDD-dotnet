using Microsoft.Extensions.DependencyInjection;
using Users.Domain;
using Users.Infrastructure;

namespace Users.Application;

public static class UsersModule
{
    public static IServiceCollection AddUsersModule(this IServiceCollection services)
    {
        services.AddSingleton<IUserRepository, InMemoryUserRepository>();
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}