using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Domain.Entite.serie.Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion;
using Examen.ApplicationCore.Domain.Entite;
using Microsoft.EntityFrameworkCore;
using Asteel.ApplicationCore.Entities;
using Asteel.ApplicationCore.Domain.Entite.ScoreCard;

namespace Examen.Infrastructure
{
    public class AsteelFlash : DbContext
    {
        // Constructeur nécessaire pour l'injection de dépendances
        public AsteelFlash(DbContextOptions<AsteelFlash> options)
            : base(options) { }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<Proto> Protos { get; set; }
        public DbSet<Vpp>vpps { get; set; }
        public DbSet<Laser> Lasers { get; set; }
        public DbSet<Dek> Dek { get; set; }
        public DbSet<SPI> Spis { get; set; }
        public DbSet<Dek> Deks { get; set; }
        public DbSet<MachineDePose> MachineDePoses { get; set; }
        public DbSet<Pdca> Pdcas { get; set; }
        public DbSet<Fai> Fais { get; set; }
        public DbSet<Aoi> Aois { get; set; }
        public DbSet<DefautAoi> DefautAois { get; set; }
        public DbSet<Four> Fours { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Rx> Rxs { get; set; }
        public DbSet<Preserie> Preseries { get; set; }

        public DbSet<VerificationCarte> verificationCartes { get; set; }
        public DbSet<Derogation> Derogations { get; set; }
        public DbSet<Absence> Absences { get; set; }
        public DbSet<DefautDetectes> DefautsDetectes { get; set; } //pr proto
        public DbSet<SuiviParReference> SuivisParReference { get; set; }
        public DbSet<SuiviHoraire> SuivisHoraires { get; set; }
        public DbSet<DefautDetecteSerie> DefautsDetectesSerie { get; set; }
        public DbSet<DerogationSerie> DerogationsSerie { get; set; }

        public DbSet<AuditFlash> AuditFlashs { get; set; }
        public DbSet <ActionCorrectiveAudit> actionCorrectiveAudits { get; set; }
        public DbSet<KPI> KPIs { get; set; }
        
       public DbSet<TopDefauts> topDefauts { get; set; }
        public  DbSet<CalculePpm> calculePpms { get; set; }
        
        public DbSet<CalculePpmGlobal> CalculePpmGlobals { get; set; }
        
        public DbSet<FpyMensuel> fpyMensuels { get; set; }
        public DbSet<RebutAnnuel> rebutAnnuels { get; set; }
        public DbSet<BilanAuditFlash> bilanAuditFlashs { get; set; }

        public DbSet<GestionProduits> GestionProduits { get; set; }
        public DbSet<ReferenceAssociee> ReferenceAssociees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

       
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Matricule);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Role).HasConversion<string>();
            });

           
            modelBuilder.Entity<Proto>()
                .HasOne(p => p.User)
                .WithMany(u => u.Protos)
                .HasForeignKey(p => p.UserMatricule)
                .OnDelete(DeleteBehavior.Restrict);

          
            modelBuilder.Entity<Proto>()
                .HasMany(p => p.UtilisateursAffectes)
                .WithMany(u => u.ProtosAffectes)
                .UsingEntity(j => j.ToTable("ProtoUserAffectation"));

            modelBuilder.Entity<Absence>()
        .Property(a => a.Statut)
        .HasConversion<string>(); 




        }
    }
}



