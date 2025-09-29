using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Microservice.Store.Api.Entities.Model
{
    [PrimaryKey(nameof(InvoiceId), nameof(ProductId))]
    public partial class InvoiceProduct
    {
        [Column(Order = 0)]
        public long InvoiceId { get; set; }

        [Column(Order = 1)]
        public short ProductId { get; set; }

        public int Quantity { get; set; }

        [ForeignKey("InvoiceId")]
        public virtual Invoice Invoice { get; set; } = null!;

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!;
    }
}