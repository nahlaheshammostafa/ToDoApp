using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TodoApp.Application.ApplicationUsers.Contracts;
using TodoApp.Application.ApplicationUsers.Services;
using TodoApp.Application.ToDoItems.Contracts;
using TodoApp.Application.ToDoItems.Mapping;
using TodoApp.Application.ToDoItems.Services;
using TodoApp.Domain.Repositories;
using TodoApp.Infrastructure.Context;
using TodoApp.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

///<summary>
///Get the connection string from appsettings.json
///</summary>
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

///<summary>
///Register the DbContext with the DI container
///</summary>
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

///<summary>
///Register Identity services with the DI container, using the AppDbContext for storage and configuring password options
///</summary>
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
   options.Password.RequiredLength = 6;
}).AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateActor = true,
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        RequireExpirationTime = true,
        ValidIssuer = builder.Configuration.GetSection("Jwt:Issuer").Value,
        ValidAudience = builder.Configuration.GetSection("Jwt:Audience").Value,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetSection("Jwt:key").Value))
    };
});

builder.Services.AddScoped<IAuthAppService, AuthAppService>();

// Add services to the container.
builder.Services.AddScoped<IToDoItemRepository, ToDoItemRepository>();
builder.Services.AddScoped<IToDoItemAppService, ToDoItemAppService>();

builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
