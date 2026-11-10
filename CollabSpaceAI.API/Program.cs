using CollabSpaceAI.Domain.Entities.App;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Infrastructure.Services;
using CollabSpaceAI.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<CollabSpaceAIDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// Repositories
builder.Services.AddScoped<IMeetingRepository, MeetingRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Application Services
builder.Services.AddScoped<IMeetingService, MeetingService>();




builder.Services.AddScoped<IAIMeetingSummaryService,AIMeetingSummaryService>();



if (builder.Environment.IsDevelopment() &&
    builder.Configuration.GetValue<bool>("AI:UseMock"))
{
    builder.Services.AddScoped<IAIService, MockAIService>();
}
else
{
    builder.Services.AddHttpClient<IAIService, OpenAIService>();
}


// Ask AI Widget
builder.Services.AddScoped<IAskAIService, AskAIService>();

// Productivity Reports
builder.Services.AddScoped<IReportsRepository, ReportsRepository>();
builder.Services.AddScoped<IReportsService, ReportsService>();

var app = builder.Build();
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
