using CollabSpaceAI.API.Hubs.ChatHub;
using CollabSpaceAI.API.Middlewares;
using CollabSpaceAI.API.Middlewares;
using CollabSpaceAI.Application.AutoMappers.ChatMessageAutoMapper;
using CollabSpaceAI.Application.AutoMappers.TaskAutoMaper;
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Application.Interfaces.Auth;
using CollabSpaceAI.Application.Interfaces.IChatServices;
using CollabSpaceAI.Application.Interfaces.TaskService;
using CollabSpaceAI.Domain.Entities.App;
using CollabSpaceAI.Domain.Entities.App;
using CollabSpaceAI.Infrastructure.Data;
using CollabSpaceAI.Infrastructure.Data;
using CollabSpaceAI.Infrastructure.Seeding;
using CollabSpaceAI.Infrastructure.Services;
using CollabSpaceAI.Infrastructure.Services.Auth;
using CollabSpaceAI.Infrastructure.Services.ChatService;
using CollabSpaceAI.Infrastructure.Services.TaskServices;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT Access Token."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

builder.Services.AddDbContext<CollabSpaceAIDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<TaskProfile>();
    cfg.AddProfile<ChatMessageProfile>();
});
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(option =>
{
    option.Password.RequiredUniqueChars = 3;
    option.Password.RequireDigit = false;
    option.Password.RequireUppercase = false;
    option.Password.RequireLowercase = false;
    option.Password.RequireNonAlphanumeric = false;
})
    .AddEntityFrameworkStores<CollabSpaceAIDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var secretKey = builder.Configuration.GetValue<string>("SecretKey");
    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = securityKey,
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
    // <--- Read the token from the SignalR query string
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/ChatMessage"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

// Services
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IChatFileService,ChatFileService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
//builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAdminUserService, AdminUserService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<AdminSeeder>();
builder.Services.AddScoped<IGoogleAuthService, GoogleAuthService>();

// Repositories
builder.Services.AddScoped<IMeetingRepository, MeetingRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Application Services
builder.Services.AddScoped<IMeetingService, MeetingService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();
builder.Services.AddCors(options =>
{
    options.AddPolicy("dev", policy => policy
        .SetIsOriginAllowed(_ => true)  
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());           
});
var app = builder.Build();
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

app.UseMiddleware<GlobalExceptionMiddleware>();

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<AdminSeeder>();
    await seeder.SeedAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("dev");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<ChatMessageHub>("/ChatMessage");

app.Run();