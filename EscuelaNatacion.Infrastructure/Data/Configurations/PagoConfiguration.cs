using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EscuelaNatacion.Infrastructure.Data.Configurations
{
    public class PagoConfiguration : IEntityTypeConfiguration<Pago>
    {
        public void Configure(EntityTypeBuilder<Pago> builder)
        {
            builder.HasKey(e => e.IdPago).HasName("PK__Pago__0941B0748E6FDCB3");

            builder.ToTable("Pago");

            builder.Property(e => e.IdPago).HasColumnName("id_pago");
            builder.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Pagado")
                .HasColumnName("estado");
            builder.Property(e => e.FechaPago)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_pago");
            builder.Property(e => e.IdEstudiante).HasColumnName("id_estudiante");
            builder.Property(e => e.MesCorrespondiente)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("mes_correspondiente");
            builder.Property(e => e.MetodoPago)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("metodo_pago");
            builder.Property(e => e.Monto)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("monto");

            builder.HasOne(d => d.IdEstudianteNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdEstudiante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pago__id_estudia__412EB0B6");
        }
    }
}
