using Microsoft.EntityFrameworkCore;
using MoneyMate.Domain.Entities;

namespace MoneyMate.Data
{
    // DbContext is the bridge between C# classes and database tables
    public class MoneyMateDbContext : DbContext
    {
        // Constructor that accepts configuration options (connection string etc.)
        public MoneyMateDbContext(DbContextOptions<MoneyMateDbContext> options)
            : base(options)
        {
        }

        // DbSet represents a table in the DB
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Transaction> Transactions => Set<Transaction>();

        // Configure how entities map to tables/columns
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Map Category to categories table
            modelBuilder.Entity<Category>(entity =>
            {
                // Set table name (optional; without this EF uses "Categories")
                entity.ToTable("categories");

                // Configure primary key
                entity.HasKey(c => c.Id);

                // Map properties
                entity.Property(c => c.Id)
                      .HasColumnName("id");

                entity.Property(c => c.Name)
                      .HasColumnName("name")
                      .HasMaxLength(100)
                      .IsRequired();

                // Enum mapping: C# enum -> integer column
                entity.Property(c => c.Type)
                      .HasColumnName("type")
                      .HasConversion<int>()   // store as int in DB
                      .IsRequired();
            });

            // Map Transaction to transactions table
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.ToTable("transactions");

                entity.HasKey(t => t.Id);

                entity.Property(t => t.Id)
                      .HasColumnName("id");

                entity.Property(t => t.Title)
                      .HasColumnName("title")
                      .HasMaxLength(200)
                      .IsRequired();

                entity.Property(t => t.Amount)
                      .HasColumnName("amount")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(t => t.Date)
                      .HasColumnName("date")
                      .IsRequired();

                entity.Property(t => t.Type)
                      .HasColumnName("type")
                      .HasConversion<int>()   // enum -> int
                      .IsRequired();

                entity.Property(t => t.CategoryId)
                      .HasColumnName("category_id")
                      .IsRequired();

                entity.Property(t => t.Notes)
                      .HasColumnName("notes");

                entity.Property(t => t.CreatedAt)
                      .HasColumnName("created_at")
                      .IsRequired();

                // Relationship: Transaction has one Category, Category has many Transactions
                entity.HasOne(t => t.Category)
                      .WithMany(c => c.Transactions)
                      .HasForeignKey(t => t.CategoryId)
                      .HasConstraintName("fk_transactions_category");
            });
        }
    }
}
