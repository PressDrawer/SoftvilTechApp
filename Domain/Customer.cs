using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class Customer
    {
        [Key]                           
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public ICollection<Invoice> Invoices { get; set; }

    }
}
