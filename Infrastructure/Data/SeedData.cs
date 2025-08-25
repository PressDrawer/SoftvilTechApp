using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public static class SeedData
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().HasData(
                                                    new Customer { Id = 1, CustomerName = "Alice Smith" },
                                                    new Customer { Id = 2, CustomerName = "Bob Johnson" },
                                                    new Customer { Id = 3, CustomerName = "Carlos Mendoza" },
                                                    new Customer { Id = 4, CustomerName = "Diana Patel" },
                                                    new Customer { Id = 5, CustomerName = "Ethan Wright" },
                                                    new Customer { Id = 6, CustomerName = "Fatima Noor" },
                                                    new Customer { Id = 7, CustomerName = "George King" },
                                                    new Customer { Id = 8, CustomerName = "Hannah Lee" },
                                                    new Customer { Id = 9, CustomerName = "Ibrahim Hassan" },
                                                    new Customer { Id = 10, CustomerName = "Julia Thompson" }
                                                );


            modelBuilder.Entity<Product>().HasData(
                                                    new Product { Id = 1, Name = "Laptop", Price = 1200.00m },
                                                    new Product { Id = 2, Name = "Smartphone", Price = 699.00m },
                                                    new Product { Id = 3, Name = "Monitor", Price = 250.00m },
                                                    new Product { Id = 4, Name = "Keyboard", Price = 75.00m },
                                                    new Product { Id = 5, Name = "Mouse", Price = 45.00m },
                                                    new Product { Id = 6, Name = "Desk Lamp", Price = 60.00m },
                                                    new Product { Id = 7, Name = "External HDD", Price = 100.00m },
                                                    new Product { Id = 8, Name = "Printer", Price = 200.00m },
                                                    new Product { Id = 9, Name = "Webcam", Price = 85.00m },
                                                    new Product { Id = 10, Name = "Office Chair", Price = 300.00m }
                                                );

            //modelBuilder.Entity<Invoice>().HasData(
            //                                        new Invoice { Id = 1, Date = new DateTime(2025, 8, 1), AmountPaid = 1200, Discount = 0, Balance = 0, CustomerId = 1 },
            //                                        new Invoice { Id = 2, Date = new DateTime(2025, 8, 2), AmountPaid = 745, Discount = 29, Balance = 0, CustomerId = 2 },
            //                                        new Invoice { Id = 3, Date = new DateTime(2025, 8, 3), AmountPaid = 950, Discount = 50, Balance = 0, CustomerId = 3 },
            //                                        new Invoice { Id = 4, Date = new DateTime(2025, 8, 4), AmountPaid = 260, Discount = 15, Balance = 0, CustomerId = 4 },
            //                                        new Invoice { Id = 5, Date = new DateTime(2025, 8, 5), AmountPaid = 145, Discount = 5, Balance = 0, CustomerId = 5 },
            //                                        new Invoice { Id = 6, Date = new DateTime(2025, 8, 6), AmountPaid = 1600, Discount = 100, Balance = 200, CustomerId = 6 },
            //                                        new Invoice { Id = 7, Date = new DateTime(2025, 8, 7), AmountPaid = 200, Discount = 0, Balance = 0, CustomerId = 7 },
            //                                        new Invoice { Id = 8, Date = new DateTime(2025, 8, 8), AmountPaid = 399, Discount = 0, Balance = 0, CustomerId = 8 },
            //                                        new Invoice { Id = 9, Date = new DateTime(2025, 8, 9), AmountPaid = 300, Discount = 0, Balance = 0, CustomerId = 9 },
            //                                        new Invoice { Id = 10, Date = new DateTime(2025, 8, 10), AmountPaid = 1150, Discount = 50, Balance = 50, CustomerId = 10 },
            //                                        new Invoice { Id = 11, Date = new DateTime(2025, 8, 11), AmountPaid = 160, Discount = 10, Balance = 0, CustomerId = 1 },
            //                                        new Invoice { Id = 12, Date = new DateTime(2025, 8, 12), AmountPaid = 780, Discount = 30, Balance = 0, CustomerId = 2 },
            //                                        new Invoice { Id = 13, Date = new DateTime(2025, 8, 13), AmountPaid = 210, Discount = 0, Balance = 0, CustomerId = 3 },
            //                                        new Invoice { Id = 14, Date = new DateTime(2025, 8, 14), AmountPaid = 1100, Discount = 100, Balance = 0, CustomerId = 4 },
            //                                        new Invoice { Id = 15, Date = new DateTime(2025, 8, 15), AmountPaid = 350, Discount = 10, Balance = 0, CustomerId = 5 }
            //                                    );
            //modelBuilder.Entity<InvoiceDetail>().HasData(
            //                                            new InvoiceDetail { InvoiceID = 1, ProductID = 1, Quantity = 2 },
            //                                            new InvoiceDetail { InvoiceID = 2, ProductID = 2, Quantity = 1 },
            //                                            new InvoiceDetail { InvoiceID = 2, ProductID = 5, Quantity = 1 },
            //                                            new InvoiceDetail { InvoiceID = 3, ProductID = 3, Quantity = 2 },
            //                                            new InvoiceDetail { InvoiceID = 4, ProductID = 6, Quantity = 1 },
            //                                            new InvoiceDetail { InvoiceID = 5, ProductID = 4, Quantity = 1 },
            //                                            new InvoiceDetail { InvoiceID = 5, ProductID = 5, Quantity = 2 },
            //                                            new InvoiceDetail { InvoiceID = 6, ProductID = 1, Quantity = 1 },
            //                                            new InvoiceDetail { InvoiceID = 6, ProductID = 7, Quantity = 2 },
            //                                            new InvoiceDetail { InvoiceID = 7, ProductID = 8, Quantity = 3 },
            //                                            new InvoiceDetail { InvoiceID = 8, ProductID = 4, Quantity = 1 },
            //                                            new InvoiceDetail { InvoiceID = 8, ProductID = 9, Quantity = 3 },
            //                                            new InvoiceDetail { InvoiceID = 9, ProductID = 10, Quantity = 1 },
            //                                            new InvoiceDetail { InvoiceID = 10, ProductID = 1, Quantity = 1 },
            //                                            new InvoiceDetail { InvoiceID = 10, ProductID = 4, Quantity = 2 },
            //                                            new InvoiceDetail { InvoiceID = 11, ProductID = 6, Quantity = 1 },
            //                                            new InvoiceDetail { InvoiceID = 12, ProductID = 3, Quantity = 5 },
            //                                            new InvoiceDetail { InvoiceID = 12, ProductID = 9, Quantity = 1 },
            //                                            new InvoiceDetail { InvoiceID = 13, ProductID = 5, Quantity = 1 },
            //                                            new InvoiceDetail { InvoiceID = 13, ProductID = 7, Quantity = 7 },
            //                                            new InvoiceDetail { InvoiceID = 14, ProductID = 2, Quantity = 1 },
            //                                            new InvoiceDetail { InvoiceID = 14, ProductID = 8, Quantity = 1 },
            //                                            new InvoiceDetail { InvoiceID = 15, ProductID = 3, Quantity = 6 },
            //                                            new InvoiceDetail { InvoiceID = 15, ProductID = 4, Quantity = 4 }
            //                                        );              




        }
    }
}
