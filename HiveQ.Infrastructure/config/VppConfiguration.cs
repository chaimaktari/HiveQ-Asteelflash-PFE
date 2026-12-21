using HiveQ.Core.Domain.Entite;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace HiveQ.Infrastructure.config
{
    public class VppConfiguration : IEntityTypeConfiguration<Vpp>
    {
        public void Configure(EntityTypeBuilder<Vpp> builder)
        {


            builder.HasOne(v => v.User)
                   .WithMany()
                   .HasForeignKey(v => v.UserMatricule)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}