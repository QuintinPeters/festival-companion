using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FestivalCompanion.Data;
using Festivalcompanion.Models;
using System.Security.Claims;

namespace Festivalcompanion.Controllers
{
    public class WalletController : Controller
    {
        private readonly FestivalCompanionContext _context;

        public WalletController(FestivalCompanionContext context)
        {
            _context = context;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        
        // GET: Wallet
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();

            var viewModel = new FestivalUserViewModel
            {
                FestivalUsers = await _context.FestivalUsers
                    .Include(fu => fu.Festival)
                    .Where(fu => fu.UserId == userId)
                    .AsNoTracking()
                    .ToListAsync(),

                Wallet = await _context.Wallet
                    .AsNoTracking()
                    .Where(w => w.FestivalUser.UserId == userId)
                    .ToListAsync()
            };

            return View(viewModel);
        }


        public async Task<IActionResult> Add()
        {
            var userId = GetUserId();

            var viewModel = new FestivalUserViewModel
            {
                Festivals = await _context.Festivals
                    .Where(f => !_context.FestivalUsers
                        .Any(fu => fu.UserId == userId && fu.FestivalId == f.Id))
                    .ToListAsync()
            };

            return View(viewModel);
        }

        // GET: Wallet/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var userId = GetUserId();

            var wallet = await _context.Wallet
                .Include(w => w.FestivalUser)
                .ThenInclude(fu => fu.Festival)
                .FirstOrDefaultAsync(w => w.FestivalUserId == id
                                          && w.FestivalUser.UserId == userId);

            if (wallet == null)
                return NotFound();

            ViewBag.Festival = wallet.FestivalUser.Festival;
            return View(wallet);
        }

        // GET: Wallet/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Wallet/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Balance")] Wallet wallet)
        {
            if (ModelState.IsValid)
            {
                _context.Add(wallet);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(wallet);
        }

        // GET: Wallet/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var festival = await _context.Festivals.FindAsync(id);
            if (festival == null)
                return NotFound();

            var festivalUser = await _context.FestivalUsers
                .FirstOrDefaultAsync(fu => fu.FestivalId == id);
            if (festivalUser == null)
                return NotFound();

            ViewBag.Festival = festival;
            return View(festivalUser);
        }

        // POST: Wallet/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Balance")] Wallet wallet)
        {
            if (id != wallet.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(wallet);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WalletExists(wallet.Id))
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
            return View(wallet);
        }

        // GET: Wallet/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wallet = await _context.Wallet
                .FirstOrDefaultAsync(m => m.Id == id);
            if (wallet == null)
            {
                return NotFound();
            }

            return View(wallet);
        }

        // POST: Wallet/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var wallet = await _context.Wallet.FindAsync(id);
            if (wallet != null)
            {
                _context.Wallet.Remove(wallet);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WalletExists(int id)
        {
            return _context.Wallet.Any(e => e.Id == id);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Join(int festivalId)
        {
            var userId = GetUserId();
            
            var festival = await _context.Festivals.FindAsync(festivalId);
            if (festival == null) return NotFound();

            var festivalUser = await _context.FestivalUsers
                .FirstOrDefaultAsync(fu => fu.UserId == userId && fu.FestivalId == festivalId);

            if (festivalUser == null)
            {
                festivalUser = new FestivalUser
                {
                    FestivalId = festivalId,
                    UserId = userId
                };

                _context.FestivalUsers.Add(festivalUser);
                await _context.SaveChangesAsync();
            }

            var hasWallet = await _context.Wallet
                .AnyAsync(wallet => wallet.FestivalUserId == festivalUser.Id);

            if (!hasWallet)
            {
                _context.Wallet.Add(new Wallet
                {
                    FestivalUserId = festivalUser.Id,
                    Balance = 0
                });
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBalance(int id, int amount)
        {
            var userId = GetUserId();

            var wallet = await _context.Wallet
                .FirstOrDefaultAsync(w => w.Id == id
                                          && w.FestivalUser.UserId == userId);

            if (wallet == null) return NotFound();

            if (amount <= 0)
            {
                return RedirectToAction(nameof(Details), new { id = wallet.FestivalUserId });
            }

            wallet.Balance += amount;

            _context.Transactions.Add(new Transaction
            {
                Date = DateTime.UtcNow,
                Amount = amount,
                Status = Transaction.TransactionStatus.Successful,
                Type = Transaction.TransactionType.Purchased,
                WalletId = wallet.Id
            });
            
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = wallet.FestivalUserId });
        }
    }
}
