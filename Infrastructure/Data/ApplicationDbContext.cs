using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)   
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<InvoiceDetail> InvoiceDetails => Set<InvoiceDetail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<InvoiceDetail>()
                .HasKey(I=>new { I.InvoiceID, I.ProductID });

            modelBuilder.Entity<InvoiceDetail>()
            .HasOne(s => s.Product)
            .WithMany(a => a.InvoiceDetails)
            .HasForeignKey(s => s.ProductID);

            modelBuilder.Entity<InvoiceDetail>()
                .HasOne(s => s.Invoce)
                .WithMany(m => m.InvoiceDetails)
                .HasForeignKey(s => s.InvoiceID);

            SeedData.Seed(modelBuilder);
        }
    }
}
