using Asteel.ApplicationCore.Domain.Entite;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;


namespace Examen.Infrastructure.config
{
    public class SpiConfiguration : IEntityTypeConfiguration<SPI>
    {
        public void Configure(EntityTypeBuilder<SPI> builder)
        {
            builder.HasKey(s => s.Id);


            builder.Property(s => s.RefProduit).IsRequired();

            // ✅ Relation avec User
            builder.HasOne(l => l.User)
                   .WithMany()
                   .HasForeignKey(l => l.UserMatricule)
                   .HasPrincipalKey(u => u.Matricule)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
