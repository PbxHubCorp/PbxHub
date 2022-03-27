using Microsoft.EntityFrameworkCore;
using PbxHubApi.Database.PbxSoundModels;

namespace PbxHubApi.Database.Contexts.Postgresql
{
    public partial class PCdynePBXSoundContext : DbContext
    {
        public PCdynePBXSoundContext()
        {
        }

        public PCdynePBXSoundContext(DbContextOptions<PCdynePBXSoundContext> options)
            : base(options)
        {
        }

        public virtual DbSet<SoundFile> SoundFiles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("User ID=postgres;Password=dev1121!;Host=localhost;Port=5432;Database=CdynePBXSound;Pooling=true;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<SoundFile>();

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
