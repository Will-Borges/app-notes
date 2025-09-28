using App.Notes.Application.Ioc;
using App.Notes.Application.Services.Auth;
using App.Notes.Domain.Interfaces;
using App.Notes.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

try
{
    var builder = WebApplication.CreateBuilder(args);
    var config = builder.Configuration;

    // Add services to the container.

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "App.Notes API",
            Version = "v1",
            Description = "API de gerenciamento de notas"
        });
    });

    builder.Services.AddScoped<INoteRepository, NoteRepository>();
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

    builder.Services.AddApplicationServices();

    var host = config["MYSQL_HOST"] ?? "localhost";
    var port = config["MYSQL_PORT"] ?? "3306";
    var database = config["MYSQL_DATABASE"] ?? "dbnotes";
    var user = config["MYSQL_USER"] ?? "root";
    var password = config["MYSQL_PASSWORD"] ?? "admin";

    var cs = $"Server={host};Port={port};Database={database};User={user};Password={password};";
    builder.Services.AddDbContext<AppDbContext>(opt => opt.UseMySql(cs, ServerVersion.AutoDetect(cs)));

    var jwtKey = builder.Configuration["Jwt:Key"]
             ?? throw new InvalidOperationException("Jwt:Key ausente");

    builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = config["Jwt:Issuer"],
            ValidAudience = config["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!))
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

   //app.UseHttpsRedirection();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    throw new ArgumentException(ex.Message);
}

