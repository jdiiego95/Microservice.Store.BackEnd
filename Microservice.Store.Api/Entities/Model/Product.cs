using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Microservice.Store.Api.Entities.Model
{
    [Index("Name", Name = "UQ_Product_Name", IsUnique = true)]
    public partial class Product
    {
        [Key]
        public short Id { get; set; }

        [StringLength(100)]
        public string Name { get; set; } = null!;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public int Stock { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime CreationDate { get; set; }
    }
}
