
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NewProject.Ui.Models.Admin;
using NewProject.UI.Services;

namespace NewProject.UI.Pages;

public class InventoryModel : PageModel
{
    private readonly AdminDashboardApiClient _dashboardApi;

    public InventoryModel(AdminDashboardApiClient dashboardApi)
    {
        _dashboardApi = dashboardApi;
    }

    public InventorySummaryDto Summary { get; private set; }
        = new();

    public double InStockPct { get; private set; }

    public double LowStockPct { get; private set; }

    public double OutOfStockPct { get; private set; }

    public string? ErrorMessage { get; private set; }

    public async Task<IActionResult> OnGetAsync(
        CancellationToken ct)
    {
        if (!IsAdmin())
        {
            return RedirectToPage("/LoginPage");
        }

        var token =
            HttpContext.Session.GetString("AuthToken")!;

        try
        {
            Summary = await _dashboardApi
                .GetInventorySummaryAsync(token, ct);

            var total =
                Summary.InStockCount +
                Summary.LowStockCount +
                Summary.OutOfStockCount;

            if (total > 0)
            {
                InStockPct = Math.Round(
                    (double)Summary.InStockCount / total * 100,
                    2);

                LowStockPct = Math.Round(
                    (double)Summary.LowStockCount / total * 100,
                    2);

                OutOfStockPct = Math.Round(
                    (double)Summary.OutOfStockCount / total * 100,
                    2);
            }
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = ex.Message;
        }

        return Page();
    }

    private bool IsAdmin()
    {
        var token =
            HttpContext.Session.GetString("AuthToken");

        var role =
            HttpContext.Session.GetString("UserRole");

        return !string.IsNullOrWhiteSpace(token)
            && string.Equals(
                role,
                "Admin",
                StringComparison.OrdinalIgnoreCase);
    }
}
