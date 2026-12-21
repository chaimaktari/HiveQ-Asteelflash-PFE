
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using HiveQ.Core.Domain.Entite.serie.HiveQ.Core.Domain.Entite.serie;

namespace HiveQ.Infrastructure.config.SerieConfig
{
    public class SuiviHoraireConfiguration : IEntityTypeConfiguration<SuiviHoraire>
    {
        public void Configure(EntityTypeBuilder<SuiviHoraire> builder)
        {
            builder.HasOne(h => h.SuiviParReference)
               .WithMany(s => s.SuivisHoraires)
               .HasForeignKey(h => h.SuiviParReferenceId)
               .OnDelete(DeleteBehavior.Cascade);

            builder.Property(h => h.ReferanceCartes)
       .HasMaxLength(50)
       .HasColumnName("ReferanceCartes");

        }
    }
}
