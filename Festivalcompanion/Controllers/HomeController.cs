using System.Diagnostics;
using System.Security.Claims;
using FestivalCompanion.Data;
using Microsoft.AspNetCore.Mvc;
using Festivalcompanion.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Festivalcompanion.Controllers;

public class HomeController(FestivalCompanionContext context) : Controller
{
    
    [Authorize]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return RedirectToAction("Login", "User");

        var user = await context.Users
            .Include(u => u.FestivalUsers)
            .ThenInclude(fu => fu.Festival)
            .FirstOrDefaultAsync(u => u.Id == int.Parse(userId));

        if (user == null)
            return NotFound();

        var nextFestival = user.FestivalUsers
            .Select(fu => fu.Festival)
            .Where(f => f.StartDate >= DateOnly.FromDateTime(DateTime.Today))
            .OrderBy(f => f.StartDate)
            .FirstOrDefault();

        ViewBag.NextFestival = nextFestival;

        return View(user);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}