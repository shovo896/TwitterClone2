using Microsoft.Extensions.DependencyInjection;
using TwitterClone.Coursework.Application.Interfaces;
using TwitterClone.Infrastructure.Repositories;

namespace TwitterClone.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IUserRepository, UserRepository>();
        services.AddSingleton<ITweetRepository, TweetRepository>();
        services.AddSingleton<IBookmarkRepository, BookmarkRepository>();
        services.AddSingleton<IFollowRepository, FollowRepository>();
        services.AddSingleton<ILikeRepository, LikeRepository>();
        services.AddSingleton<IRetweetRepository, RetweetRepository>();
        services.AddSingleton<IMessageRepository, MessageRepository>();
        services.AddSingleton<INotificationRepository, NotificationRepository>();
        return services;
    }
}
