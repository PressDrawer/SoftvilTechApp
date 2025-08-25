using Application.Dtos;
using Application.IServices;
using Domain.IRepositories;

namespace Application.Implementations
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepo;
        public InvoiceService(IInvoiceRepository invoiceRepo)  
        { 
            this._invoiceRepo = invoiceRepo;
        }
        public async Task<CreateInvoiceDto> AddInvoice(CreateInvoiceDto invoice)
        {
            return await _invoiceRepo.CreateInvoice(invoice);    
        }

        public async Task<List<GetInvoicesDto>> AllInvoices()
        {
            return await _invoiceRepo.GetAllInvoices();  
        }

        public async Task<InvoicePrintDto> GetInvoiceById(int invoiceId)
        {
            return await _invoiceRepo.GetInvoice(invoiceId);  
        }
    }
}
