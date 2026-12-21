using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using HiveQ.Core.Domain.Entite.serie.Cahier_de_passasion;

namespace HiveQ.Infrastructure.config.SerieConfig
{
    public class DefautDetecteConfiguration : IEntityTypeConfiguration<DefautDetecteSerie>
    {
        public void Configure(EntityTypeBuilder<DefautDetecteSerie> builder)
        {
            builder.HasIndex(d => new { d.SuiviParReferenceId, d.NumIntervention })
             .IsUnique(); 
        }
    }
}
