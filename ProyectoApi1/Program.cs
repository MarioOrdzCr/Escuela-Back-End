using ApplicationCore;
using ApplicationCore.Interface;
using Infrastructure;
using Infrastucture;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDataQueries(); 

builder.Services.AddServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("Sistema de Escuela API")
            .WithTheme(ScalarTheme.Moon) // Hay temas como 'Purple', 'Mars', 'Night'
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });

}



app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
