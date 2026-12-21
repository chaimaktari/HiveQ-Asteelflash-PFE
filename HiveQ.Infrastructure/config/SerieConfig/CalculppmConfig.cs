using HiveQ.Core.Domain.Entite.ScoreCard;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HiveQ.Infrastructure.config.SerieConfig
{
    public class CalculppmConfig : IEntityTypeConfiguration<CalculePpm>
    {
        public void Configure(EntityTypeBuilder<CalculePpm> builder)
        {
            builder
    .HasOne(p => p.SuiviParReference)
       .WithMany(s => s.CalculesPpm)
       .HasForeignKey(p => p.SuiviParReferenceId)
   .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
