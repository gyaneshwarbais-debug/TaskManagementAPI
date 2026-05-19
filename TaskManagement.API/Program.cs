using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

using System.IO;
using System.Reflection;
using System.Text;
using TaskManagement.API.Extensions;
using TaskManagement.API.Middleware;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Interfaces.Repositories;
using TaskManagement.Application.Interfaces.Security;
using TaskManagement.Application.Interfaces.Services;
using TaskManagement.Application.Services;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Infrastructure.Repositories;
using TaskManagement.Infrastructure.Services;


var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// jwt authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// Repository DI
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseMiddleware<ExceptionMiddleware>();
app.UseCustomExceptionMiddleware();

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthentication();

app.UseAuthorization();

// Diagnostic wrapper to reveal LoaderExceptions that cause ReflectionTypeLoadException
try
{
    app.MapControllers();
}
catch (ReflectionTypeLoadException rtle)
{
    var logPath = Path.Combine(Directory.GetCurrentDirectory(), "type_load_errors.txt");
    File.AppendAllText(logPath, $"[{DateTime.UtcNow:O}] ReflectionTypeLoadException during MapControllers{Environment.NewLine}");

    Console.WriteLine("ReflectionTypeLoadException during MapControllers. Inspect LoaderExceptions below and type_load_errors.txt in project folder.");
    for (int i = 0; i < rtle.LoaderExceptions.Length; i++)
    {
        var le = rtle.LoaderExceptions[i];
        var text = $"LoaderException[{i}]: {le?.ToString() ?? "<null>"}{Environment.NewLine}";
        Console.WriteLine(text);
        File.AppendAllText(logPath, text);
        if (le is FileNotFoundException fnf && !string.IsNullOrEmpty(fnf.FusionLog))
        {
            var fusion = $"  FusionLog: {fnf.FusionLog}{Environment.NewLine}";
            Console.WriteLine(fusion);
            File.AppendAllText(logPath, fusion);
        }
    }

    // also show the Types array (some entries may be null)
    if (rtle.Types != null)
    {
        for (int i = 0; i < rtle.Types.Length; i++)
        {
            var t = rtle.Types[i];
            var typeLine = $"Type[{i}]: {(t?.FullName ?? "<null>")}{Environment.NewLine}";
            Console.WriteLine(typeLine);
            File.AppendAllText(logPath, typeLine);
        }
    }

    // rethrow so process still fails visibly if you want that behavior
    throw;
}
catch (Exception ex)
{
    Console.WriteLine("Unexpected exception while mapping controllers: " + ex);
    throw;
}

app.Run();