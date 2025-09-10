using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Shipping
{
    [Key]
    public int ShippingId { get; set; }

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Price must be non-negative.")]
    [Column(TypeName = "decimal(18,0)")]
    public decimal Price { get; set; }

    [Required]
    [StringLength(100)]
    public string Ward { get; set; }

    [Required]
    [StringLength(100)]
    public string District { get; set; }

    [Required]
    [StringLength(100)]
    public string City { get; set; }
    [StringLength(100)]
    public string Country { get; set; } = "Vietnam";

    public string ZipCode { get; set; }
    public enum ShippingMethodType
    {
        [Display(Name = "Giao hàng tiêu chuẩn")]
        Standard,

        [Display(Name = "Giao hàng nhanh")]
        Express,

        [Display(Name = "Giao hàng trong ngày")]
        SameDay
    }


    public ShippingMethodType ShippingMethod { get; set; }

    public DateTime? EstimatedDeliveryDate { get; set; }
    public bool IsActive { get; set; }

}
