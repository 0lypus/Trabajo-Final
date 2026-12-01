using Gimnasio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gimnasio.Data
{
    public static class DbInitializer
    {
        public static async Task InicializarAsync(AppDbContext context)
        {
            var hayPersonas = await context.Personas.AnyAsync();
            if (hayPersonas)
            {
                return;
            }

            var profesores = new[]
            {
                new Profesor(
                    "Ana",
                    "López",
                    "ana.lopez@gimnasio.com",
                    "555-1001",
                    "Yoga y pilates"),
                new Profesor(
                    "Carlos",
                    "Ruiz",
                    "carlos.ruiz@gimnasio.com",
                    "555-1002",
                    "Fuerza y musculación"),
                new Profesor(
                    "Lucía",
                    "Torres",
                    "lucia.torres@gimnasio.com",
                    "555-1003",
                    "Cardio y functional")
            };
            context.Profesores.AddRange(profesores);

            var socios = new[]
            {
                new Socio(
                    "Martina",
                    "Gómez",
                    "martina.gomez@mail.com",
                    "555-2001",
                    "S-001",
                    DateTime.Today.AddDays(45)),
                new Socio(
                    "Joaquín",
                    "Pérez",
                    "joaquin.perez@mail.com",
                    "555-2002",
                    "S-002",
                    DateTime.Today.AddDays(60)),
                new Socio(
                    "Valeria",
                    "Sosa",
                    "valeria.sosa@mail.com",
                    "555-2003",
                    "S-003",
                    DateTime.Today.AddDays(-5)),
                new Socio(
                    "Nicolás",
                    "Díaz",
                    "nicolas.diaz@mail.com",
                    "555-2004",
                    "S-004",
                    DateTime.Today.AddDays(90))
            };
            context.Socios.AddRange(socios);

            await context.SaveChangesAsync();

            var clases = new[]
            {
                new Clase(
                    "Yoga para principiantes",
                    "Clase de introducción al yoga",
                    DateTime.Today.AddDays(2).AddHours(9),
                    60,
                    3,
                    profesores[0]),
                new Clase(
                    "Funcional",
                    "Entrenamiento funcional en circuito",
                    DateTime.Today.AddDays(3).AddHours(18),
                    45,
                    2,
                    profesores[2]),
                new Clase(
                    "Musculación",
                    "Rutina de fuerza para todos los niveles",
                    DateTime.Today.AddDays(4).AddHours(10),
                    60,
                    5,
                    profesores[1])
            };
            context.Clases.AddRange(clases);

            await context.SaveChangesAsync();

            var inscripciones = new[]
            {
                new Inscripcion(socios[0], clases[0]),
                new Inscripcion(socios[1], clases[0])
            };
            context.Inscripciones.AddRange(inscripciones);

            await context.SaveChangesAsync();
        }
    }
}
