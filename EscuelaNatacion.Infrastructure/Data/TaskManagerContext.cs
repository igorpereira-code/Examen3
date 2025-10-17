using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace EscuelaNatacion.Infrastructure.Data;

public partial class TaskManagerContext : DbContext
{
    public TaskManagerContext()
    {
    }

    public TaskManagerContext(DbContextOptions<TaskManagerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Curso> Cursos { get; set; }

    public virtual DbSet<Estudiante> Estudiantes { get; set; }

    public virtual DbSet<Notificacion> Notificacions { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Relación Estudiante - Pago
        modelBuilder.Entity<Pago>()
            .HasOne(p => p.IdEstudianteNavigation)
            .WithMany(e => e.Pagos) 
            .HasForeignKey(p => p.IdEstudiante)
            .OnDelete(DeleteBehavior.Cascade);

        // Relación Estudiante - Notificacion
        modelBuilder.Entity<Notificacion>()
            .HasOne(n => n.IdEstudianteNavigation)
            .WithMany(e => e.Notificacions) 
            .HasForeignKey(n => n.IdEstudiante)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Conversor de DateOnly -> DateTime
        var dateOnlyConverter = new ValueConverter<DateOnly, DateTime>(
            d => d.ToDateTime(TimeOnly.MinValue),
            d => DateOnly.FromDateTime(d));

        var nullableDateOnlyConverter = new ValueConverter<DateOnly?, DateTime?>(
            d => d.HasValue ? d.Value.ToDateTime(TimeOnly.MinValue) : null,
            d => d.HasValue ? DateOnly.FromDateTime(d.Value) : null);

        // Aplica el conversor a todas las propiedades DateOnly
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var properties = entityType.ClrType.GetProperties()
                .Where(p => p.PropertyType == typeof(DateOnly) || p.PropertyType == typeof(DateOnly?));

            foreach (var property in properties)
            {
                if (property.PropertyType == typeof(DateOnly))
                    modelBuilder.Entity(entityType.Name).Property(property.Name).HasConversion(dateOnlyConverter);
                else
                    modelBuilder.Entity(entityType.Name).Property(property.Name).HasConversion(nullableDateOnlyConverter);
            }
        }

        base.OnModelCreating(modelBuilder);
    }

}
