using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Models;

namespace SuperzSmart.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ============ AUTH ============
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<SalaryPayment> SalaryPayments => Set<SalaryPayment>();
    

        // ============ INVENTORY ============
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Attendance> Attendance => Set<Attendance>();

        // ============ PURCHASE ============
        public DbSet<Purchase> Purchases => Set<Purchase>();

        public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();

        // ============ STOCK ============
        public DbSet<StockLedger> StockLedger => Set<StockLedger>();
        public DbSet<Sale> Sales => Set<Sale>();
        public DbSet<SaleItem> SaleItems => Set<SaleItem>();

        // =========== Customer ==============
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<CustomerCreditAccount> CustomerCreditAccounts => Set<CustomerCreditAccount>();
        public DbSet<CustomerCreditTransaction> CustomerCreditTransactions => Set<CustomerCreditTransaction>();

        //=====
        public DbSet<Shift> Shifts => Set<Shift>();

        public DbSet<ChartOfAccount> ChartOfAccounts => Set<ChartOfAccount>();

        public DbSet<Expense> Expenses => Set<Expense>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ========= Accounts =========
            modelBuilder.Entity<ChartOfAccount>()
                .HasKey(x => x.AccountId);

            modelBuilder.Entity<Expense>()
                .HasOne(e => e.CreatedByUser)
                .WithMany()
                .HasForeignKey(e => e.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Expense>()
                .HasOne(e => e.Account)
                .WithMany()
                .HasForeignKey(e => e.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // ========= Customer Credit =========
            modelBuilder.Entity<CustomerCreditTransaction>()
                .HasKey(x => x.CreditTranId);

            modelBuilder.Entity<CustomerCreditAccount>()
                .HasKey(x => x.CustomerId);

            modelBuilder.Entity<CustomerCreditAccount>()
                .HasOne(x => x.Customer)
                .WithOne(c => c.CreditAccount)
                .HasForeignKey<CustomerCreditAccount>(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CustomerCreditTransaction>()
                .HasOne(t => t.Customer)
                .WithMany(c => c.CreditTransactions)
                .HasForeignKey(t => t.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CustomerCreditTransaction>()
                .HasOne(t => t.CreatedByUser)
                .WithMany()
                .HasForeignKey(t => t.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // ========= Salary =========
            modelBuilder.Entity<SalaryPayment>()
                .HasOne(s => s.PaidByUser)
                .WithMany()
                .HasForeignKey(s => s.PaidBy)
                .OnDelete(DeleteBehavior.Restrict);

            // ========= Sales =========
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.CreatedByUser)
                .WithMany()
                .HasForeignKey(s => s.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SaleItem>()
                .HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // ========= Auth =========
            modelBuilder.Entity<UserRole>()
                .HasKey(x => new { x.UserId, x.RoleId });

            // ========= Purchase =========
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.CreatedByUser)
                .WithMany()
                .HasForeignKey(p => p.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // ========= Stock =========
            modelBuilder.Entity<StockLedger>()
                .HasOne(s => s.CreatedByUser)
                .WithMany()
                .HasForeignKey(s => s.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // ========= Attendance =========
            modelBuilder.Entity<Attendance>()
                .HasIndex(x => new { x.EmployeeId, x.AttDate })
                .IsUnique();

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.MarkedByUser)
                .WithMany()
                .HasForeignKey(a => a.MarkedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // ✅ FIX: connect Shift navigation to avoid ShiftId1
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Shift)
                .WithMany(s => s.Attendance)
                .HasForeignKey(a => a.ShiftId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
