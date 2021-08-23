using Microsoft.EntityFrameworkCore;
using PbxHubApi.Database.PbxSoundModels;

namespace PbxHubApi.Database.Contexts
{
    public partial class CdynePBXSoundContext : DbContext
    {
        public CdynePBXSoundContext()
        {
        }

        public CdynePBXSoundContext(DbContextOptions<CdynePBXSoundContext> options)
            : base(options)
        {
        }

        public virtual DbSet<SoundFile> SoundFiles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=ORF1SVDPBX166;Initial Catalog=CdynePBXSound;User ID=pbxuser; Password=Fj239GF^2");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<SoundFile>(entity =>
            {
                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.ExpirationDate).HasDefaultValueSql("('2999-01-01')");

                entity.Property(e => e.LastAccessDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.SoundFileId).IsUnicode(false);

                entity.Property(e => e.SoundId).HasDefaultValueSql("(newid())");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
