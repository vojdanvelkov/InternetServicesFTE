using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using HotelApiEF.DAL.Entities;

namespace HotelApiEF.DAL.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Guest> Guests { get; set; }
        public DbSet<Room> Rooms { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Guest>(entity =>
            {
                entity.ToTable("Guests");
                entity.HasKey(g => g.Id);
                entity.Property(g => g.Id).ValueGeneratedOnAdd();
                entity.Property(g => g.FirstName).IsRequired().HasMaxLength(200);
                entity.Property(g => g.LastName).IsRequired().HasMaxLength(400);
                entity.Property(g => g.Address).IsRequired().HasMaxLength(600);
                entity.Property(g => g.DOB).IsRequired();
                entity.Property(g => g.Nationality).IsRequired();
                entity.Property(g => g.CheckInDate).IsRequired();
                entity.Property(g => g.CheckOutDate).IsRequired();

                entity.HasOne(g => g.Room)
                      .WithMany(r => r.Guests)
                      .HasForeignKey(g => g.RoomId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Room>(entity =>
            {
                entity.ToTable("Rooms");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Id).ValueGeneratedOnAdd();
                entity.Property(r => r.Number).IsRequired();
                entity.Property(r => r.Floor).IsRequired();
                entity.Property(r => r.Type).IsRequired();
            });
        }
    }
}