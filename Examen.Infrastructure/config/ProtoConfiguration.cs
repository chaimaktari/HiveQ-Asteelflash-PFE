using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Asteel.ApplicationCore.Domain.Entite;

namespace Examen.Infrastructure.config
{
    public class ProtoConfiguration : IEntityTypeConfiguration<Proto>
    {
        public void Configure(EntityTypeBuilder<Proto> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.RefProduit)
                   .IsRequired();

            builder.HasOne(p => p.User)
           .WithMany() // pas de navigation dans User
           .HasForeignKey(p => p.UserMatricule)
           .HasPrincipalKey(u => u.Matricule)
           .OnDelete(DeleteBehavior.Cascade);
            
builder.Navigation(p => p.User).IsRequired(false);

        }

    }
}
