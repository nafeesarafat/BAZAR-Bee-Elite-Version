
using System.ComponentModel.DataAnnotations;

namespace NewProject.UI.Models;

public class ProductDto
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string? Description { get; set; }

    public string SKU { get; set; } = "";

    public string Slug { get; set; } = "";

    public decimal Price { get; set; }

    public decimal? CompareAtPrice { get; set; }

    // Present in admin responses.
    // Null in public responses.
    public decimal? CostPrice { get; set; }

    public decimal DiscountPercentage { get; set; }

    public decimal? Weight { get; set; }

    public int? WarrantyMonths { get; set; }

    public int StockQuantity { get; set; }

    public int MinimumStockLevel { get; set; }

    public bool IsNewArrival { get; set; }

    public long ViewCount { get; set; }

    public long SoldCount { get; set; }

    public string? ImageUrl { get; set; }

    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public int BrandId { get; set; }

    public string? BrandName { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }
}


public class ProductFormInput
{
    [Required]
    [StringLength(160, MinimumLength = 2)]
    public string Name { get; set; } = "";

    [StringLength(2000)]
    public string Description { get; set; } = "";

    [Required]
    [StringLength(50, MinimumLength = 2)]
    [RegularExpression(
        @"^[A-Za-z0-9][A-Za-z0-9\-_]*$")]
    public string SKU { get; set; } = "";

    [StringLength(200)]
    [RegularExpression(
        @"^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    public string? Slug { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999")]
    public decimal Price { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal? CompareAtPrice { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal CostPrice { get; set; }

    [Range(typeof(decimal), "0.001", "9999999999")]
    public decimal? Weight { get; set; }

    [Range(0, 1200)]
    public int? WarrantyMonths { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    [Range(0, int.MaxValue)]
    public int MinimumStockLevel { get; set; } = 5;

    public bool IsNewArrival { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int BrandId { get; set; }
}
