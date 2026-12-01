using Gimnasio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gimnasio.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Persona> Personas
        {
            get { return Set<Persona>(); }
        }

        public DbSet<Socio> Socios
        {
            get { return Set<Socio>(); }
        }

        public DbSet<Profesor> Profesores
        {
            get { return Set<Profesor>(); }
        }

        public DbSet<Clase> Clases
        {
            get { return Set<Clase>(); }
        }

        public DbSet<Inscripcion> Inscripciones
        {
            get { return Set<Inscripcion>(); }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Persona>(tabla =>
            {
                tabla.HasDiscriminator<string>("TipoPersona")
                     .HasValue<Socio>("Socio")
                     .HasValue<Profesor>("Profesor");

                tabla.Property(p => p.Nombre).HasMaxLength(80).IsRequired();
                tabla.Property(p => p.Apellido).HasMaxLength(80).IsRequired();
                tabla.Property(p => p.Email).HasMaxLength(120).IsRequired();
                tabla.Property(p => p.Telefono).HasMaxLength(30).IsRequired();
            });

            modelBuilder.Entity<Socio>(tabla =>
            {
                tabla.Property(s => s.NumeroSocio).HasMaxLength(30).IsRequired();
                tabla.Property(s => s.FechaVencimiento).HasColumnType("date");
            });

            modelBuilder.Entity<Profesor>(tabla =>
            {
                tabla.Property(p => p.Especialidad).HasMaxLength(100).IsRequired();
            });

            modelBuilder.Entity<Clase>(tabla =>
            {
                tabla.HasKey(c => c.Id);
                tabla.Property(c => c.Nombre).HasMaxLength(100).IsRequired();
                tabla.Property(c => c.Descripcion).HasMaxLength(300);
                tabla.Property(c => c.FechaHora).HasColumnType("datetime2");
                tabla.HasOne(c => c.Profesor)
                     .WithMany(p => p.Clases)
                     .HasForeignKey(c => c.ProfesorId)
                     .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Inscripcion>(tabla =>
            {
                tabla.HasKey(i => i.Id);
                tabla.Property(i => i.FechaInscripcion).HasColumnType("datetime2");
                tabla.HasOne(i => i.Socio)
                     .WithMany(s => s.Inscripciones)
                     .HasForeignKey(i => i.SocioId)
                     .OnDelete(DeleteBehavior.Restrict);
                tabla.HasOne(i => i.Clase)
                     .WithMany(c => c.Inscripciones)
                     .HasForeignKey(i => i.ClaseId)
                     .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
