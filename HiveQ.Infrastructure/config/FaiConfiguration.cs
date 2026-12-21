using HiveQ.Core.Domain.Entite;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace HiveQ.Infrastructure.config
{
    public class FaiConfiguration : IEntityTypeConfiguration<Fai>
    {
        public void Configure(EntityTypeBuilder<Fai> builder)
        {
            builder.HasMany(f => f.Defauts)
                   .WithOne(d => d.Fai)
                   .HasForeignKey(d => d.FaiId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}