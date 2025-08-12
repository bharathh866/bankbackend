
using Infinity_Bank.Models.Authentication;
using Microsoft.EntityFrameworkCore;
using System;
namespace Infinity_Bank.Models
{
    public class BankDbContext:DbContext
    {

        public BankDbContext(DbContextOptions<BankDbContext> optionsBuilder) : base(optionsBuilder)
        { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           

            optionsBuilder.UseSqlServer("Server=BHARATH_S\\MSSQLSERVER08;Database=InfinityBankDb;Trusted_Connection=True;TrustServerCertificate=True;");

        }
        public DbSet<User> Users { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<LoanType> LoanTypes { get; set; }
        public DbSet<LoanRepayment> LoanRepayments { get; set; }

        public DbSet<RefreshToken> RefreshTokens { get; set; }

    }
}
