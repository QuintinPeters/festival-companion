using FestivalCompanion.Data;
using Microsoft.AspNetCore.Mvc;

namespace Festivalcompanion.Controllers
{
    public class WristbandController(FestivalCompanionContext context) : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

    }
}
