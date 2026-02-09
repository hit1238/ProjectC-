using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookShopRe1zz.Entities;
using Microsoft.EntityFrameworkCore;



namespace BookShopRe1zz.Data
{
    public class BookContext : DbContext
    {
        public DbSet<Book> Books => Set<Book>();
        public DbSet<User> Users => Set<User>();

        public DbSet<Reserved> Reservations => Set<Reserved>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=bookkk_db;Username=postgres;Password=1234");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Reserved>()
                .HasKey(r => new { r.UserId, r.BookId });

            modelBuilder.Entity<Reserved>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reservation)
                .HasForeignKey(r => r.UserId);

            modelBuilder.Entity<Reserved>()
                .HasOne(r => r.Book)
                .WithMany(b => b.Reservation)
                .HasForeignKey(r => r.BookId).IsRequired(false);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.PreviousBook)
                .WithOne(b => b.NextBook)
                .HasForeignKey<Book>(a => a.PreviousBookId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}