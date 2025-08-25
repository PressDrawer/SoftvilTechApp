using Application.Dtos;
using Domain;
using Domain.IRepositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public InvoiceRepository(ApplicationDbContext dbContext) 
        {
            _dbContext = dbContext;     
        }
        public async Task<CreateInvoiceDto> CreateInvoice(CreateInvoiceDto invoice)
        {
            var saveInvoice = new Invoice()
            {
                CustomerId = invoice.CustomerId,
                Date = DateTime.Now,
                TotalAmount = invoice.TotalAmount,
                AmountPaid = invoice.AmountPaid,
                Discount = invoice.Discount,
                Balance = invoice.Balance,
                InvoiceDetails = invoice.Items.Select(p => new InvoiceDetail
                {
                    ProductID = p.ProductId,
                    Quantity = p.Quantity
                }).ToList()
            };
                
            await _dbContext.AddAsync(saveInvoice); 
            await _dbContext.SaveChangesAsync();
            return invoice;
        }

        public async Task<List<GetInvoicesDto>> GetAllInvoices()
        {
            var invoices = await _dbContext.Invoices
                                            //.Where(i=>i.CustomerId.Equals(customerId))
                                            .Select(i => new GetInvoicesDto
                                            {
                                                Id= i.Id,
                                                Date = i.Date,
                                            }).AsNoTracking().ToListAsync();
            return invoices;
        }

        public async Task<InvoicePrintDto> GetInvoice(int invoiceId)
        {
            var invoicePrint = await (from i in _dbContext.Invoices
                                      join c in _dbContext.Customers
                                      on i.CustomerId equals c.Id
                                      where i.Id == invoiceId
                                      select new InvoicePrintDto
                                      {
                                          CustomerName = c.CustomerName,
                                          Date = i.Date,
                                          TotalAmount = i.TotalAmount,
                                          AmountPaid = i.AmountPaid,
                                          Discount = i.Discount,
                                          Balance = i.Balance,
                                          Items = i.InvoiceDetails.Select(p => new InvoiceItemDto
                                          {
                                              ProductName = p.Product.Name,
                                              Quantity = p.Quantity,
                                          }).ToList(),

                                      }).AsNoTracking().FirstOrDefaultAsync();
            return invoicePrint;
        }
    }
}
