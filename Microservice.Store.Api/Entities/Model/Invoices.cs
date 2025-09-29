using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Microservice.Store.Api.Entities.Model
{
    public partial class Invoice
    {
        [Key]
        public long Id { get; set; }

        public int AccountId { get; set; }

        [StringLength(100)]
        public string CustomerName { get; set; } = null!;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime InvoiceDate { get; set; }

        public virtual ICollection<InvoiceProduct> InvoiceProducts { get; set; } = new List<InvoiceProduct>();
    }
}