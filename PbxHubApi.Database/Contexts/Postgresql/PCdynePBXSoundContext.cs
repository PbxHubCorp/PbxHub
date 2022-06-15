using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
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

        public virtual DbSet<Message> Messages { get; set; }
        public virtual DbSet<SoundFile> SoundFiles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Host=postgresdev;Username=sounduser;Password=sounduser1234;Database=CdynePBXSound");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Message>(entity =>
            {
                entity.Property(e => e.Id).UseIdentityAlwaysColumn();
            });

            modelBuilder.Entity<SoundFile>(entity =>
            {
                entity.Property(e => e.Id).UseIdentityAlwaysColumn();
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
