using TwitterClone.Coursework.Application.Interfaces;
using TwitterClone.Coursework.Application.Services;
using TwitterClone.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddInfrastructure();
builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddSingleton<ITweetService, TweetService>();
builder.Services.AddSingleton<IBookmarkService, BookmarkService>();
builder.Services.AddSingleton<IFollowService, FollowService>();
builder.Services.AddSingleton<ILikeService, LikeService>();
builder.Services.AddSingleton<IRetweetService, RetweetService>();
builder.Services.AddSingleton<IMessageService, MessageService>();
builder.Services.AddSingleton<INotificationService, NotificationService>();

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
