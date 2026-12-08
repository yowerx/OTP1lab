using FitnessClubApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitnessClubApp.Data
{
    public class DataContext : DbContext
    {
        private const string ConnectionString =
            @"Server=localhost;Port=5432;Database=fitness_club_db;User Id=postgres;Password=postgres;";

        public DbSet<Client> Clients { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<MembershipType> MembershipTypes { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<Visit> Visits { get; set; }
        public DbSet<ClientClass> ClientClasses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql(ConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Один-ко-многим: Trainer -> Class
            modelBuilder.Entity<Class>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasOne(x => x.Trainer)
                    .WithMany(t => t.Classes)
                    .HasForeignKey(x => x.TrainerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Один-ко-многим: Client -> Membership и MembershipType -> Membership
            modelBuilder.Entity<Membership>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasOne(x => x.Client)
                    .WithMany(c => c.Memberships)
                    .HasForeignKey(x => x.ClientId)
                    .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(x => x.MembershipType)
                    .WithMany(mt => mt.Memberships)
                    .HasForeignKey(x => x.MembershipTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Один-ко-многим: Visit -> Membership, Class, Client, Trainer
            modelBuilder.Entity<Visit>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasOne(x => x.Membership)
                    .WithMany(m => m.Visits)
                    .HasForeignKey(x => x.MembershipId)
                    .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(x => x.Class)
                    .WithMany(c => c.Visits)
                    .HasForeignKey(x => x.ClassId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne(x => x.Client)
                    .WithMany(c => c.Visits)
                    .HasForeignKey(x => x.ClientId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne(x => x.Trainer)
                    .WithMany(t => t.Visits)
                    .HasForeignKey(x => x.TrainerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Многие-ко-многим: Client <-> Class через промежуточную таблицу ClientClass
            modelBuilder.Entity<ClientClass>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => new { x.ClientId, x.ClassId }).IsUnique();

                b.HasOne(x => x.Client)
                    .WithMany(c => c.ClientClasses)
                    .HasForeignKey(x => x.ClientId)
                    .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(x => x.Class)
                    .WithMany(c => c.ClientClasses)
                    .HasForeignKey(x => x.ClassId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}