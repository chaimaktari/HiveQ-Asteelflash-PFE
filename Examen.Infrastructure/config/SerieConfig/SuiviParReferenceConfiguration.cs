using Asteel.ApplicationCore.Domain.Entite.serie;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.config.SerieConfig
{
    public class SuiviParReferenceConfiguration : IEntityTypeConfiguration<SuiviParReference>
    {
        public void Configure(EntityTypeBuilder<SuiviParReference> builder)
        {
            // Configuration de la table
            builder.ToTable("SuivisParReferenceSerie"); // Nom de table personnalisé si nécessaire

            // Configuration de la clé primaire
            builder.HasKey(s => s.Id);

            // Configuration des relations
            builder.HasMany(s => s.SuivisHoraires)
                   .WithOne(h => h.SuiviParReference)
                   .HasForeignKey(h => h.SuiviParReferenceId)
                   .OnDelete(DeleteBehavior.Cascade); // Suppression en cascade des suivis horaires

            builder.HasMany(s => s.DefautsDetectes)
                   .WithOne(d => d.SuiviParReference)
                   .HasForeignKey(d => d.SuiviParReferenceId)
                   .OnDelete(DeleteBehavior.Cascade); // Suppression en cascade des défauts

           builder.HasMany(s => s.DerogationsSerie)
                   .WithOne(d => d.SuiviParReference)
                   .HasForeignKey(d => d.SuiviParReferenceId)
                   .OnDelete(DeleteBehavior.Cascade);


            // Configuration des propriétés
            builder.Property(s => s.ReferanceCartes)
                   .IsRequired()
                   .HasMaxLength(50)
                   .HasColumnName("ReferenceCartes"); // Nom de colonne personnalisé

            builder.Property(s => s.ligne)
                   .IsRequired();

            builder.Property(s => s.CartesKO)
                   .IsRequired();

            builder.Property(s => s.TotalProduit)
                   .IsRequired();

            builder.Property(s => s.PPM)
                   .HasColumnType("decimal(18,3)")
                   .IsRequired();

            builder.Property(s => s.FPY)
                   .HasColumnType("decimal(18,3)")
                   .IsRequired();

            builder.Property(s => s.DateImport)
                   .IsRequired()
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(s => s.NomFichier)
                   .HasMaxLength(255);

            builder.HasOne(s => s.User)
         .WithMany()
         .HasPrincipalKey(u => u.Matricule)  // Spécifie que User.Matricule est la clé
         .HasForeignKey(s => s.Matricule)    // Spécifie que SuiviParReference.Matricule est la FK
         .IsRequired(false)                  // Si la relation peut être nulle
         .OnDelete(DeleteBehavior.Restrict);
            // Index
            builder.HasIndex(s => s.ReferanceCartes)
                   .IsUnique(); // Si ReferenceCartes doit être unique


            builder.HasMany(s => s.CalculesPpm)
                   .WithOne(p => p.SuiviParReference)
                   .HasForeignKey(p => p.SuiviParReferenceId)
                   .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
