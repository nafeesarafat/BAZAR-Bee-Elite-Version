
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NewProject.UI.Models;
using NewProject.UI.Services;

namespace NewProject.UI.Pages;

public class ProductFormModel : PageModel
{
    private readonly ProductApiClient _products;
    private readonly ShoppingApiClient _shopping;

    public ProductFormModel(
        ProductApiClient products,
        ShoppingApiClient shopping)
    {
        _products = products;
        _shopping = shopping;
    }

    [BindProperty]
    public ProductFormInput Input { get; set; } = new();

    public string? ExistingImageUrl { get; private set; }

    public string? ErrorMessage { get; private set; }

    public bool IsEdit { get; private set; }

    public List<CategoryDto> Categories { get; private set; } = [];

    public List<BrandDto> Brands { get; private set; } = [];

    // =====================================================
    // GET: ADD OR EDIT PRODUCT
    // =====================================================

    public async Task<IActionResult> OnGetAsync(
        int? id,
        CancellationToken ct)
    {
        if (!IsAdmin())
            return RedirectToPage("/LoginPage");

        IsEdit = id.HasValue;

        try
        {
            await LoadCatalogAsync(ct);

            if (id is null)
            {
                Input = new ProductFormInput
                {
                    IsActive = true,
                    MinimumStockLevel = 5
                };

                return Page();
            }

            var product = await _products.GetByIdAsync(
                id.Value,
                Token(),
                ct);

            if (product is null)
                return NotFound();

            Input = new ProductFormInput
            {
                Name = product.Name,
                Description = product.Description ?? "",

                SKU = product.SKU,
                Slug = product.Slug,

                Price = product.Price,
                CompareAtPrice = product.CompareAtPrice,
                CostPrice = product.CostPrice ?? 0,

                Weight = product.Weight,
                WarrantyMonths = product.WarrantyMonths,

                StockQuantity = product.StockQuantity,
                MinimumStockLevel = product.MinimumStockLevel,

                IsNewArrival = product.IsNewArrival,

                CategoryId = product.CategoryId,
                BrandId = product.BrandId,

                ImageUrl = product.ImageUrl,
                IsActive = product.IsActive
            };

            ExistingImageUrl =
                _products.ImageUrl(product.ImageUrl);

            return Page();
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = ex.Message;

            return Page();
        }
    }

    // =====================================================
    // LOAD CATEGORY AND BRAND
    // =====================================================

    private async Task LoadCatalogAsync(
        CancellationToken ct)
    {
        Categories = await _shopping.GetCategoriesAsync(ct);

        Brands = await _shopping.GetBrandsAsync(ct);
    }

    // =====================================================
    // POST: SAVE PRODUCT
    // =====================================================

    public async Task<IActionResult> OnPostSaveAsync(
        int? id,
        CancellationToken ct)
    {
        if (!IsAdmin())
            return RedirectToPage("/LoginPage");

        IsEdit = id.HasValue;

        if (!ModelState.IsValid)
        {
            await LoadCatalogAsync(ct);

            ExistingImageUrl =
                _products.ImageUrl(Input.ImageUrl);

            return Page();
        }

        try
        {
            if (id.HasValue)
            {
                await _products.UpdateAsync(
                    id.Value,
                    Input,
                    Token(),
                    ct);
            }
            else
            {
                await _products.CreateAsync(
                    Input,
                    Token(),
                    ct);
            }

            TempData["SuccessMessage"] = IsEdit
                ? "Product updated successfully."
                : "Product added successfully.";

            return RedirectToPage("/Dashboard");
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = ex.Message;

            await LoadCatalogAsync(ct);

            ExistingImageUrl =
                _products.ImageUrl(Input.ImageUrl);

            return Page();
        }
    }

    // =====================================================
    // AUTHENTICATION
    // =====================================================

    private string Token()
    {
        return HttpContext.Session.GetString("AuthToken")!;
    }

    private bool IsAdmin()
    {
        return
            !string.IsNullOrWhiteSpace(
                HttpContext.Session.GetString("AuthToken"))
            &&
            string.Equals(
                HttpContext.Session.GetString("UserRole"),
                "Admin",
                StringComparison.OrdinalIgnoreCase);
    }
}
