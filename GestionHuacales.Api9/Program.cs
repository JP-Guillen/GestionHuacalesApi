using GestionHuacales.Api9.DAL;
using GestionHuacales.Api9.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var ConStr = builder.Configuration.GetConnectionString("ConStr");

builder.Services.AddDbContextFactory<Contexto>(o => o.UseSqlite(ConStr));
builder.Services.AddScoped<RegistroServices>();
builder.Services.AddScoped<TipoServices>();

var app = builder.Build();

 app.UseSwagger();
 app.UseSwaggerUI(c=>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Gestion Huacales API v1");
        c.RoutePrefix = "swagger";
    });
// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{ 
//}
app.MapOpenApi();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
