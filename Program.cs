using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TaskFlowWebApi.Data;
using TaskFlowWebApi.Repositories;
using TaskFlowWebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------------------
// DATABASE: SQL SERVER
// -------------------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

// -------------------------------------------------------------
// JWT AUTHENTICATION
// -------------------------------------------------------------
var jwtKey = builder.Configuration["Jwt:Key"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// -------------------------------------------------------------
// CONTROLLERS + SWAGGER
// -------------------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();     // Required for Swagger
builder.Services.AddSwaggerGen();               // Enable Swagger

// -------------------------------------------------------------
// DEPENDENCY INJECTION
// -------------------------------------------------------------
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();

var app = builder.Build();

// -------------------------------------------------------------
// MIDDLEWARE PIPELINE
// -------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Default test endpoint
app.MapGet("/", () => "TaskFlow API is running with Swagger enabled");

// Map controllers
app.MapControllers();

app.Run();