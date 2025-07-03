using Asteel.ApplicationCore.Domain.Entite;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.config
{
    public class MachineDePoseConfiguration : IEntityTypeConfiguration<MachineDePose>
    {
        public void Configure(EntityTypeBuilder<MachineDePose> builder)
        {
            builder.HasKey(m => m.Id);


            builder.Property(m => m.RefProduit).IsRequired();

            // ✅ Relation avec User : RESTE
            builder.HasOne(l => l.User)
                   .WithMany()
                   .HasForeignKey(l => l.UserMatricule)
                   .HasPrincipalKey(u => u.Matricule)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}