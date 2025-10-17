using Microsoft.AspNetCore.Builder;
using ClearerAssesment.Data;
using ClearerAssesment.Entities;
using ClearerAssesment.Interface;
using ClearerAssesment.Repositories;
using ClearerAssesment.Security;
using ClearerAssesment.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "AuthService API", Version = "v1" });
    // Add JWT header input in swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter JWT with Bearer",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer"} },
            new string[] {}
        }
    });
});

builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddSingleton<JwtGenerator>();
var jwtGen = new JwtGenerator(builder.Configuration);
builder.Services.AddSingleton(jwtGen);
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = jwtGen.GetValidationParameters();
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// seed one user optionally
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
    // ensure DB created
    ctx.Database.EnsureCreated();
    // optional: seed admin user for testing
    if (!ctx.Users.Any())
    {
        var hashed = BCrypt.Net.BCrypt.HashPassword("Password@123", workFactor: 12);
        ctx.Users.Add(new User
        {
            Username = "seeduser",
            Email = "seed@local",
            PasswordHash = hashed
        });
        ctx.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
app.UseSwagger();
app.UseSwaggerUI();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

