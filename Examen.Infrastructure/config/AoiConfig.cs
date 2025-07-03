using Asteel.ApplicationCore.Domain.Entite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Examen.Infrastructure.config
{
    public class AoiConfig : IEntityTypeConfiguration<Aoi>
    {
        public void Configure(EntityTypeBuilder<Aoi> builder)
        {
            builder.HasKey(a => a.Id);

            // 🎯 Relation Aoi ➜ Proto via RefProduit
            builder
                .HasOne(a => a.Proto)
                .WithMany(p => p.Aois)
                .HasForeignKey(a => a.RefProduit)
                .HasPrincipalKey(p => p.RefProduit)
                .OnDelete(DeleteBehavior.Cascade);

            // 🎯 Relation Aoi ➜ Liste de Défauts (1-N)
            builder
                .HasMany(a => a.Defauts)
                .WithOne(d => d.Aoi)
                .HasForeignKey(d => d.AoiId)
                .OnDelete(DeleteBehavior.Cascade);

            // 🔒 Contraintes supplémentaires si besoin
            builder
                .Property(a => a.RefProduit)
                .IsRequired();
        }
    }
        }

