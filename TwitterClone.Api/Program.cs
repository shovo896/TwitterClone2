using TwitterClone.Api.Data;
using TwitterClone.Api.Options;
using TwitterClone.Api.Services;
using TwitterClone.Application;
using TwitterClone.Application.Repositories;
using TwitterClone.Application.Services;
using CourseworkContracts = TwitterClone.Coursework.Application.Interfaces;
using CourseworkServices = TwitterClone.Coursework.Application.Services;
using CourseworkRepositories = TwitterClone.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<TweetStore>();
builder.Services.AddSingleton<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services
    .AddOptions<TwitterSettings>()
    .Bind(builder.Configuration.GetSection(TwitterSettings.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddSingleton<UserRepository>();
builder.Services.AddSingleton<CourseworkContracts.IUserRepository, CourseworkUserRepository>();
builder.Services.AddSingleton<CourseworkContracts.IUserService, CourseworkServices.UserService>();
builder.Services.AddSingleton<CourseworkContracts.ITweetRepository, CourseworkRepositories.TweetRepository>();
builder.Services.AddSingleton<CourseworkContracts.ITweetService, CourseworkServices.TweetService>();
builder.Services.AddSingleton<CourseworkContracts.IBookmarkRepository, CourseworkRepositories.BookmarkRepository>();
builder.Services.AddSingleton<CourseworkContracts.IBookmarkService, CourseworkServices.BookmarkService>();
builder.Services.AddSingleton<CourseworkContracts.IFollowRepository, CourseworkRepositories.FollowRepository>();
builder.Services.AddSingleton<CourseworkContracts.IFollowService, CourseworkServices.FollowService>();
builder.Services.AddSingleton<CourseworkContracts.ILikeRepository, CourseworkRepositories.LikeRepository>();
builder.Services.AddSingleton<CourseworkContracts.ILikeService, CourseworkServices.LikeService>();
builder.Services.AddSingleton<CourseworkContracts.IRetweetRepository, CourseworkRepositories.RetweetRepository>();
builder.Services.AddSingleton<CourseworkContracts.IRetweetService, CourseworkServices.RetweetService>();
builder.Services.AddSingleton<CourseworkContracts.IMessageRepository, CourseworkRepositories.MessageRepository>();
builder.Services.AddSingleton<CourseworkContracts.IMessageService, CourseworkServices.MessageService>();
builder.Services.AddSingleton<CourseworkContracts.INotificationRepository, CourseworkRepositories.NotificationRepository>();
builder.Services.AddSingleton<CourseworkContracts.INotificationService, CourseworkServices.NotificationService>();

var app = builder.Build();

app.UseExceptionHandler();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", utc = DateTime.UtcNow }))
    .WithName("HealthCheck");

app.Run();

public partial class Program;
