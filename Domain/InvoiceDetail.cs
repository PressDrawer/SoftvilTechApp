namespace Domain
{
    public class InvoiceDetail
    {
            public int InvoiceID { get; set; }
            public Invoice Invoce { get; set; }

            public int ProductID { get; set; }
            public Product Product { get; set; }

            public int Quantity { get; set; }
            
        
    }
}
