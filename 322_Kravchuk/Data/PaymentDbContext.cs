using _322_Kravchuk.Models;
using System.Collections.Generic;
using System.Data.Entity; // ВАЖНО: добавь эту директиву

namespace _322_Kravchuk.Data
{
    public class PaymentDbContext : DbContext
    {
        public PaymentDbContext() : base("DbConnection")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Настройка связей между таблицами
            modelBuilder.Entity<Payment>()
                .HasRequired(p => p.User)
                .WithMany(u => u.Payments)
                .HasForeignKey(p => p.UserId);

            modelBuilder.Entity<Payment>()
                .HasRequired(p => p.Category)
                .WithMany(c => c.Payments)
                .HasForeignKey(p => p.CategoryId);

            base.OnModelCreating(modelBuilder);
        }
    }
}