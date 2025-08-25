using Application.Dtos;

namespace Application.IServices
{
    public interface IInvoiceService
    {
        Task<CreateInvoiceDto> AddInvoice(CreateInvoiceDto invoice);
        Task<List<GetInvoicesDto>> AllInvoices();
        Task<InvoicePrintDto> GetInvoiceById(int invoiceId);
    }
}
