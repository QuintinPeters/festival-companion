using FestivalCompanion.Data;
using Microsoft.AspNetCore.Mvc;

namespace Festivalcompanion.Controllers;

public class QuestController(FestivalCompanionContext context) : Controller
{
        public async Task<IActionResult> Index()
        {
            return View();
        }
}