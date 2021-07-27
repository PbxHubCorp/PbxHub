using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using PbxHubApi.Common.Databases.Microsoft.PbxSound.Models;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.PbxSound.Data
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
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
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
