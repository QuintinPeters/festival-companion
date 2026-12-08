using FestivalCompanion.Data;
using Festivalcompanion.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Festivalcompanion.Controllers;

public class FestivalController : Controller
{
    private readonly FestivalCompanionContext _context;

    public FestivalController(FestivalCompanionContext context)
    {
        _context = context;
    }

    // GET: Festival
    public async Task<IActionResult> Index()
    {
        var viewModel = new FestivalWalletViewModel
        {
            Wallet = await _context.Wallet.ToListAsync(),
            Festivals = await _context.Festivals.ToListAsync()
        };

        return View(viewModel);
    }
}