using Application.Dtos;
using Application.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;
        public InvoiceController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        [HttpGet("{id}")]  
        public async Task<ActionResult<InvoicePrintDto>> InvoiceById(int id)
        {
            var invoice = await _invoiceService.GetInvoiceById(id);
            if(invoice == null)
            {
                return NotFound();
            }
            return invoice; 
        }

        [HttpPost]  
        public async Task<ActionResult<CreateInvoiceDto>> CreateInvoice(CreateInvoiceDto invoice)
        {
            return await _invoiceService.AddInvoice(invoice);     
        }


        [HttpGet("/invoices")]
        public async Task<ActionResult<List<GetInvoicesDto>>> GetAllInvoices()
        {
            var invoices = await _invoiceService.AllInvoices();
            if (invoices == null)
            { 
                return NotFound();
            }
            return Ok(invoices);    
        }

    }
}