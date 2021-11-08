using Microsoft.EntityFrameworkCore;
using PbxHubApi.Database.PbxSoundModels;

namespace PbxHubApi.Database.Contexts.SqlServer
{
    public partial class SCdynePBXSoundContext : DbContext
    {
        public SCdynePBXSoundContext()
        {
        }

        public SCdynePBXSoundContext(DbContextOptions<SCdynePBXSoundContext> options)
            : base(options)
        {
        }

        public virtual DbSet<SoundFile> SoundFiles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=ORF1SVDPBX166;Initial Catalog=CdynePBXSound;User ID=pbxuser; Password=Fj239GF^2");
                //optionsBuilder.UseSqlServer("Data Source=DESKTOP-MQ7Q7CF\\SQLEXPRESS;Initial Catalog=CdynePBXSound;User ID=bohan;Password=dev1121");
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
