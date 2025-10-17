using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EscuelaNatacion.Infrastructure.Data.Configurations
{
    public class NotificacionConfiguration : IEntityTypeConfiguration<Notificacion>
    {
        public void Configure(EntityTypeBuilder<Notificacion> builder)
        {
            builder.HasKey(e => e.IdNotificacion).HasName("PK__Notifica__8270F9A5CC3ED445");

            builder.ToTable("Notificacion");

            builder.Property(e => e.IdNotificacion).HasColumnName("id_notificacion");
            builder.Property(e => e.Estado)
                .HasDefaultValue(false)
                .HasColumnName("estado");
            builder.Property(e => e.FechaEnvio)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_envio");
            builder.Property(e => e.IdEstudiante).HasColumnName("id_estudiante");
            builder.Property(e => e.Mensaje)
                .HasColumnType("text")
                .HasColumnName("mensaje");
            builder.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tipo");
            builder.Property(e => e.Titulo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("titulo");

            builder.HasOne(d => d.IdEstudianteNavigation).WithMany(p => p.Notificacions)
                .HasForeignKey(d => d.IdEstudiante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Notificac__id_es__45F365D3");
        }
    }
}
