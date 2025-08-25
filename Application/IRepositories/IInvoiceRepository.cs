
using Application.Dtos;

namespace Domain.IRepositories
{
    public interface IInvoiceRepository
    {
        Task<CreateInvoiceDto> CreateInvoice(CreateInvoiceDto invoice);
        Task<List<GetInvoicesDto>> GetAllInvoices();
        Task<InvoicePrintDto> GetInvoice(int invoiceId);
    }
}
