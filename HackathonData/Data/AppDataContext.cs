using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HackathonData.Models;
namespace HackathonData.Data
{
    public sealed class AppDataContext:DbContext
    {
        public DbSet<HackathonResults> HackathonResults => Set<HackathonResults>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite($"Data Source=GichiivePISDACHIN.db").EnableSensitiveDataLogging(false);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HackathonResults>(entity => entity.HasKey(p => p.ID));

            modelBuilder.Entity<HackathonResults>(entity =>
             entity.Property(p => p.TeamName)
             .IsRequired()
             .HasMaxLength(100));

            modelBuilder.Entity<HackathonResults>(entity =>
             entity.Property(p => p.ProjectName)
             .IsRequired()
             .HasMaxLength(120));

            modelBuilder.Entity<HackathonResults>(entity =>
             entity.Property(p => p.Category)
             .IsRequired()
             .HasMaxLength(50));

            modelBuilder.Entity<HackathonResults>()
            .Property(p => p.EventDate)
            .IsRequired()                
            .HasColumnType("date");

            modelBuilder.Entity<HackathonResults>(entity =>
             entity.Property(p => p.Score)
             .IsRequired()
             .HasColumnType("decimal(5,2)"));

            modelBuilder.Entity<HackathonResults>()
            .Property(p => p.Members)
            .IsRequired();

            modelBuilder.Entity<HackathonResults>()
                .Property(p => p.Captain)
                .IsRequired()
                .HasMaxLength(100);

        }

    }
}
