
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewProject.Api.Data;
using NewProject.Api.DTOs;
using System.Security.Claims;

namespace NewProject.Api.Controllers;

[ApiController]
[Route("api/account")]
[Authorize(Roles = "Customer")]
public class AccountController : ControllerBase
{
    private readonly AppDbContext _db;

    public AccountController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetProfile()
    {
        int id = int.Parse(User.FindFirstValue(
            ClaimTypes.NameIdentifier)!);

        var user = await _db.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        return Ok(new
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        });
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile(UpdateProfileRequest request)
    {
        int id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var user = await _db.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        user.FullName = request.FullName.Trim();

        await _db.SaveChangesAsync();

        return Ok(new
        {
            Message = "Profile updated successfully.",
            FullName = user.FullName,
            Email = user.Email
        });
    }
}
