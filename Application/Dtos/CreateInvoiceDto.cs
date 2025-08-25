using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class CreateInvoiceDto
    {
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal Discount { get; set; }
        public decimal Balance { get; set; }
        public int CustomerId { get; set; }
        public List<InvoiceItemDto> Items { get; set; }     
    }
}
