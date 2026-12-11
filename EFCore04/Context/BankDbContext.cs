using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using EFCore04.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore04.Context
{
    internal class BankDbContext : DbContext
    {
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=localhost\SQLEXPRESS;Database=BankDb;Trusted_Connection=True;");
            }
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           

            // Branch
            modelBuilder.Entity<Branch>( entity =>
            {
                entity.HasKey(b => b.Code);
                entity.Property(b => b.Code).IsRequired().HasMaxLength(20);
                entity.HasIndex(b => b.Code).IsUnique();
                entity.Property(b => b.Name).IsRequired().HasMaxLength(100);
                entity.Property(b => b.Address).IsRequired().HasMaxLength(250);
                entity.Property(b => b.PhoneNumber).IsRequired().HasMaxLength(25);

                // Branch (M) -> Manager (1)
                entity.HasOne(b => b.Manager)
                      .WithMany( m => m.Branches)
                      .HasForeignKey(b => b.ManagerId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Manager
            modelBuilder.Entity<Manager>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.FullName).IsRequired().HasMaxLength(120);
                entity.Property(m => m.Email).IsRequired().HasMaxLength(120);
                entity.Property(m => m.PhoneNumber).IsRequired().HasMaxLength(25);
                entity.Property(m => m.HireDate).HasColumnType("date");
            });

            // Customer
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.FullName).IsRequired().HasMaxLength(120);
                entity.Property(c => c.NationalId).IsRequired().HasMaxLength(30);
                entity.HasIndex(c => c.NationalId).IsUnique();
                entity.Property(c => c.DateOfBirth).HasColumnType("date");
                entity.Property(c => c.Email).IsRequired().HasMaxLength(120);
                entity.Property(c => c.PhoneNumber).IsRequired().HasMaxLength(25);
                entity.Property(c => c.Address).IsRequired().HasMaxLength(250);
                entity.Property(c => c.CustomerType).HasConversion<string>().HasMaxLength(20);
            });

            // Account
            modelBuilder.Entity<Account>( entity =>
            {
                entity.HasKey(a => a.AccountNumber);
                entity.Property(a => a.AccountNumber).IsRequired().HasMaxLength(30);
                entity.HasIndex(a => a.AccountNumber).IsUnique();
                entity.Property(a => a.CurrentBalance).HasColumnType("decimal(18,2)");
                entity.Property(a => a.AccountType).HasConversion<string>().HasMaxLength(20);
                entity.Property(a => a.OpenDate).HasColumnType("date");

                // Account (M) -> Branch (1)
                entity.HasOne(a => a.Branches)
                      .WithMany( b => b.Accounts)
                      .HasForeignKey(a => a.BranchId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // CustomerAccount (Join Table)
            modelBuilder.Entity<CustomerAccount>(entity =>
            {
                entity.ToTable("CustomerAccount");
                entity.HasKey(ca => new { ca.CustomerId, ca.AccountNumber });

                entity.Property(ca => ca.OwnerShipType).HasConversion<string>().HasMaxLength(20);
                entity.Property(ca => ca.accountStatus).HasConversion<string>().HasMaxLength(20);
                entity.Property(ca => ca.OwnerShipStartDate).HasColumnType("date");

                entity.HasOne(ca => ca.Customer)
                      .WithMany(c => c.CustomerAccounts)
                      .HasForeignKey(ca => ca.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ca => ca.Account)
                      .WithMany(a => a.CustomerAccounts)
                      .HasForeignKey(ca => ca.AccountNumber)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Transaction
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(t => t.TransactionId);
                entity.Property(t => t.TransactionId).IsRequired().HasMaxLength(40);
                entity.HasIndex(t => t.TransactionId).IsUnique();
                entity.Property(t => t.Amount).HasColumnType("decimal(18,2)");
                entity.Property(t => t.TransactionType).HasConversion<string>().HasMaxLength(20);
                entity.Property(t => t.note).HasMaxLength(300);

                // Transaction (M) -> Account (1)
                entity.HasOne(t => t.Account)
                      .WithMany(a => a.Transactions)
                      .HasForeignKey(t => t.AccountNumber)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Seeding: Managers & Branches
            modelBuilder.Entity<Manager>().HasData(
                new Manager
                {
                    Id = 1,
                    FullName = "Tarek Hassan",
                    Email = "tarek.hassan@nationalbank.com",
                    PhoneNumber = "01001112233",
                    HireDate = new DateTime(2020, 3, 15)
                },
                new Manager
                {
                    Id = 2,
                    FullName = "Heba Mahmoud",
                    Email = "heba.mahmoud@nationalbank.com",
                    PhoneNumber = "01004445566",
                    HireDate = new DateTime(2021, 7, 1)
                }
            );

            modelBuilder.Entity<Branch>().HasData(
                new Branch
                {
                    Code = 1,
                    Id = "CAI-01",
                    Name = "Cairo Main Branch",
                    Address = "10 Tahrir Square, Cairo",
                    PhoneNumber = "0227940001",
                    ManagerId = 1
                },
                new Branch
                {
                    Code = 2,
                    Id = "ALX-01",
                    Name = "Alexandria Branch",
                    Address = "25 Corniche Road, Alexandria",
                    PhoneNumber = "035820002",
                    ManagerId = 2
                }
            );
        }
    }
}
