using AuthService;
using AuthService.Repositories;
using Microsoft.EntityFrameworkCore;
using AuthService.TokenService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", b =>
        b.SetIsOriginAllowed(_ => true)
         .AllowAnyMethod()
         .AllowAnyHeader()
         .AllowCredentials());
});

builder.Services.AddScoped<UserRepository>();
builder.Services.AddSingleton<ITokenService, TokenService>();

builder.Services.AddControllers();


builder.Services.AddDbContext<AuthContext>(options => 
    options.UseNpgsql(builder.Configuration.GetConnectionString("AuthCS")));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.MapControllers();

app.Run();
