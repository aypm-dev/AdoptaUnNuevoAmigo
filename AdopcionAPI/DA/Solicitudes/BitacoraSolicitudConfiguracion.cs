using Abstracciones.Solicitudes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DA.Solicitudes;

public class BitacoraSolicitudConfiguracion : IEntityTypeConfiguration<BitacoraSolicitud>
{
    public void Configure(EntityTypeBuilder<BitacoraSolicitud> b)
    {
        b.ToTable("BitacoraSolicitudes");
        b.HasKey(e => e.Id);

        b.Property(e => e.EstadoAnterior)
            .HasConversion<string>()
            .HasMaxLength(25);

        b.Property(e => e.EstadoNuevo)
            .HasConversion<string>()
            .HasMaxLength(25)
            .IsRequired();

        b.Property(e => e.UsuarioCorreo)
            .IsRequired()
            .HasMaxLength(150);

        b.Property(e => e.Comentario)
            .HasMaxLength(500);

        b.Property(e => e.FechaUtc)
            .IsRequired();

        b.HasOne(e => e.Solicitud)
            .WithMany()
            .HasForeignKey(e => e.SolicitudId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(e => new { e.SolicitudId, e.FechaUtc });
    }
}
