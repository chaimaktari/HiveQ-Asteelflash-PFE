using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion;

namespace Examen.Infrastructure.config.SerieConfig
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
