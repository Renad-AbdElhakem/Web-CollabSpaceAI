using CollabSpaceAI.Application.AutoMappers.TaskAutoMaper;
using CollabSpaceAI.Application.Interfaces.TaskService;
using CollabSpaceAI.Domain.Entities.App;
using CollabSpaceAI.Infrastructure.Data;
using CollabSpaceAI.Infrastructure.Services.TaskServices;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<CollabSpaceAIDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<TaskProfile>();
});
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddScoped<ITaskService, TaskService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
