using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using SmartQueue.Application.Interface;
using SmartQueue.Application.Repository;
using SmartQueue.Application.Service;
using SmartQueue.Application.Validation;
using SmartQueue.Persistence;
using SmartQueue.Persistence.Repository;
using SmartQueue.WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionString 'DefaultConnection' tapılmadı.");

builder.Services.AddDbContext<SmartQueueDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IQueueTicketRepository, QueueTicketRepository>();
builder.Services.AddScoped<IQueueTicketService, QueueTicketService>();

builder.Services.AddFluentValidation();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "SmartQueue.WebApi v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();