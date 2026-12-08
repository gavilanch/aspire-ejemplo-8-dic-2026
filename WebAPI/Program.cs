using Microsoft.EntityFrameworkCore;
using WebAPI.Datos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.AddSqlServerDbContext<ApplicationDbContext>("webAPIDB");
builder.EnrichSqlServerDbContext<ApplicationDbContext>();
builder.AddRedisOutputCache("redis");

builder.AddServiceDefaults();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseOutputCache();

app.MapGet("/personas", async (ApplicationDbContext context, CancellationToken cancellationToken) =>
{
    var personas = await context.Personas.ToListAsync();
    return Results.Ok(personas);
}).CacheOutput();

app.MapDefaultEndpoints();

app.Run();

