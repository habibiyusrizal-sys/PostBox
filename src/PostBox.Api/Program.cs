using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PostBox.Api.Contracts;
using PostBox.Api.EndPoints;
using PostBox.Api.Validators;
using PostBox.Application.Entities;
using PostBox.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
string connectionString =
    builder.Configuration.GetConnectionString("PostBoxDb")
    ?? throw new InvalidOperationException("Connection string 'PostBoxDb' not found");

builder.Services.AddDbContext<PostBoxDbContext>(options => options.UseSqlServer(connectionString));

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddValidatorsFromAssemblyContaining<IngestEventRequestValidator>();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapEventEndpoints();

app.Run();
