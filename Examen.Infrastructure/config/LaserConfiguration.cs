using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Asteel.ApplicationCore.Domain.Entite;


public class LaserConfiguration : IEntityTypeConfiguration<Laser>
{
    public void Configure(EntityTypeBuilder<Laser> builder)
    {
        builder.HasKey(l => l.Contenue);

    
        builder.Property(l => l.RefProduit).IsRequired();

        // ✅ Relation avec User : RESTE
        builder.HasOne(l => l.User)
               .WithMany()
               .HasForeignKey(l => l.UserMatricule)
               .HasPrincipalKey(u => u.Matricule)
               .OnDelete(DeleteBehavior.Restrict);

    }
}
