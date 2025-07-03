using Asteel.ApplicationCore.Domain.Entite;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;


namespace Examen.Infrastructure.config
{

    public class DefautDetectesConfig : IEntityTypeConfiguration<DefautDetectes>
    {
        public void Configure(EntityTypeBuilder<DefautDetectes> builder)
        {
            builder.HasKey(d => d.Id);


            // 🔗 Relation avec User
            builder.HasOne(d => d.User)
                   .WithMany()
                   .HasForeignKey(d => d.UserMatricule)
                   .OnDelete(DeleteBehavior.Restrict);

           


        }
    }
}