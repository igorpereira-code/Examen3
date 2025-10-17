using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EscuelaNatacion.Infrastructure.Data.Configurations
{
    public class CursoConfiguration : IEntityTypeConfiguration<Curso>
    {
        public void Configure(EntityTypeBuilder<Curso> builder)
        {
            builder.HasKey(e => e.IdCurso).HasName("PK__Curso__5D3F750284E29EF4");

            builder.ToTable("Curso");

            builder.Property(e => e.IdCurso).HasColumnName("id_curso");
            builder.Property(e => e.CuotaMensual)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("cuota_mensual");
            builder.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            builder.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            builder.Property(e => e.Horario)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("horario");
            builder.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
        }

    }
}
