using Asteel.ApplicationCore.Domain.Entite;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.config
{
    public class DekConfiguration : IEntityTypeConfiguration<Dek>
    {
        public void Configure(EntityTypeBuilder<Dek> builder)
        {
            builder.HasKey(d => d.Id);


            builder.Property(d => d.RefProduit).IsRequired();

            // ✅ Relation avec User : RESTE
            builder.HasOne(d => d.User)
                   .WithMany()
                   .HasForeignKey(d => d.UserMatricule)
                   .HasPrincipalKey(u => u.Matricule)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
