using Gimnasio.Business;
using Gimnasio.Data;
using Gimnasio.Entities;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", policy =>
    {
        policy.AllowAnyOrigin();
        policy.AllowAnyHeader();
        policy.AllowAnyMethod();
    });
});

builder.Services.AddScoped<ISocioRepositorio, SocioRepositorio>();
builder.Services.AddScoped<IProfesorRepositorio, ProfesorRepositorio>();
builder.Services.AddScoped<IClaseRepositorio, ClaseRepositorio>();
builder.Services.AddScoped<IInscripcionRepositorio, InscripcionRepositorio>();

builder.Services.AddScoped<SocioService>();
builder.Services.AddScoped<ClaseService>();
builder.Services.AddScoped<InscripcionService>();
builder.Services.AddScoped<ProfesorService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("GimnasioDb")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (app.Environment.IsDevelopment() == false)
{
    app.UseHttpsRedirection();
}

app.UseRouting();

app.UseCors("PermitirFrontend");

app.UseAuthorization();

app.MapControllers();

if (builder.Configuration.GetValue<bool>("AplicarMigracionesAlIniciar"))
{
    using (var scope = app.Services.CreateScope())
    {
        var contexto = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            await contexto.Database.MigrateAsync();
            await DbInitializer.InicializarAsync(contexto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "No se pudo inicializar la base de datos. Revisá la cadena de conexión.");
        }
    }
}

app.Run();
