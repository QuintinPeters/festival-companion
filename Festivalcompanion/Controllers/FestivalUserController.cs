using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FestivalCompanion.Data;
using Festivalcompanion.Models;
using Microsoft.AspNetCore.Authorization;

namespace Festivalcompanion.Controllers
{
    public class FestivalUserController(FestivalCompanionContext _context) : Controller
    {

        // GET: FestivalUser
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return RedirectToAction("Login", "User");

            var festivalUsers = await _context.FestivalUsers
                .Include(fu => fu.Festival)
                .Where(fu => fu.UserId == int.Parse(userId))
                .ToListAsync();

            return View(festivalUsers);
        }
        // GET: FestivalUser/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var festivalUser = await _context.FestivalUsers
                .Include(f => f.Festival)
                .Include(f => f.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (festivalUser == null)
            {
                return NotFound();
            }

            return View(festivalUser);
        }

        // GET: FestivalUser/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return RedirectToAction("Login", "User");

            var parsedUserId = int.Parse(userId);

            var addedFestivalIds = await _context.FestivalUsers
                .Where(fu => fu.UserId == parsedUserId)
                .Select(fu => fu.FestivalId)
                .ToListAsync();

            var festivals = await _context.Festivals
                .Where(f => f.EndDate >= DateOnly.FromDateTime(DateTime.Today))
                .Where(f => !addedFestivalIds.Contains(f.Id))
                .OrderBy(f => f.StartDate)
                .ToListAsync();

            return View(festivals);
        }

        // POST: FestivalUser/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int festivalId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out var parsedUserId))
                return RedirectToAction("Login", "User");

            var alreadyJoined = await _context.FestivalUsers
                .AnyAsync(fu => fu.FestivalId == festivalId && fu.UserId == parsedUserId);

            if (alreadyJoined)
                return RedirectToAction(nameof(Index));

            var festivalUser = new FestivalUser
            {
                FestivalId = festivalId,
                UserId = parsedUserId
            };

            var wallet = new Wallet
            {
                Balance = 0,
                FestivalUser = festivalUser
            };

            _context.Wallet.Add(wallet);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: FestivalUser/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var festivalUser = await _context.FestivalUsers.FindAsync(id);
            if (festivalUser == null)
            {
                return NotFound();
            }
            ViewData["FestivalId"] = new SelectList(_context.Festivals, "Id", "Id", festivalUser.FestivalId);
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Email", festivalUser.UserId);
            return View(festivalUser);
        }

        // POST: FestivalUser/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FestivalId,UserId")] FestivalUser festivalUser)
        {
            if (id != festivalUser.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(festivalUser);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FestivalUserExists(festivalUser.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["FestivalId"] = new SelectList(_context.Festivals, "Id", "Id", festivalUser.FestivalId);
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Email", festivalUser.UserId);
            return View(festivalUser);
        }

        // GET: FestivalUser/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var festivalUser = await _context.FestivalUsers
                .Include(f => f.Festival)
                .Include(f => f.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (festivalUser == null)
            {
                return NotFound();
            }

            return View(festivalUser);
        }

        // POST: FestivalUser/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var festivalUser = await _context.FestivalUsers.FindAsync(id);
            if (festivalUser != null)
            {
                _context.FestivalUsers.Remove(festivalUser);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FestivalUserExists(int id)
        {
            return _context.FestivalUsers.Any(e => e.Id == id);
        }
    }
}
