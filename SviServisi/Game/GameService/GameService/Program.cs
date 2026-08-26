using GameService.Model.CardCatalog;
using GameService.Serialization;
using GameService.Hubs;
using GameService.Services.GameSessionService;
using GameService.Services.GameBuilderService;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using GameService.Services.Messaging;
using Srbopoly.Services.Messaging;
using GameService.Services.GameLogicService;
using GameService.Services.Messaging.PersistanceMessaging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IGameSessionManager, GameSessionManager>();
builder.Services.AddSingleton<IConnectionRegistry, ConnectionRegistry>();
builder.Services.AddSingleton<ICardCatalog, CardCatalog>();
builder.Services.AddSingleton<IGameFactory, GameFactory>();
builder.Services.AddTransient<IGameBuilder, GameBuilder>();
builder.Services.AddScoped<GameCreator>();

builder.Services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();
builder.Services.AddHostedService<RabbitMqInitializer>();
builder.Services.AddHostedService<GameStartedConsumer>();

builder.Services.AddHostedService<TurnTimeoutMonitor>();

builder.Services.AddHttpClient<IGameStatePersistenceService, GameStatePersistenceService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["PersistenceService:BaseUrl"]!);
});

builder.Services.AddSignalR()
    .AddJsonProtocol(options =>
    {
        options.PayloadSerializerOptions.PropertyNamingPolicy = GameJsonOptions.Default.PropertyNamingPolicy;
        foreach (var converter in GameJsonOptions.Default.Converters)
            options.PayloadSerializerOptions.Converters.Add(converter);
    });

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
            ValidateLifetime = true
        };

        
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/gamehub"))
                    context.Token = accessToken;

                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapHub<GameHub>("/gamehub");

app.Run();
