using System.ComponentModel.DataAnnotations;

namespace Firmeza.Api.Contracts.Sales;

public class SaleCreateItemDto
{
    [Required]
    public int ProductId { get; set; }

    [Range(typeof(decimal), "0.01", "999999999999.99")]
    public decimal Quantity { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal Discount { get; set; }
}
