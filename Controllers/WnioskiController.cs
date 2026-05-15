using Lab9EgzaminKomisyjny.Data;
using Lab9EgzaminKomisyjny.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab9EgzaminKomisyjny.Controllers
{
	public class WnioskiController : Controller
	{
		private readonly ApplicationDbContext _context;

		public WnioskiController(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<IActionResult> Index()
		{
			var wnioski = await _context.WnioskiEgzaminKomisyjny
				.OrderByDescending(w => w.DataZlozenia)
				.ToListAsync();

			return View(wnioski);
		}

		public IActionResult Create()
		{
			return View(new WniosekEgzaminKomisyjny());
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(WniosekEgzaminKomisyjny wniosek)
		{
			if (!ModelState.IsValid)
			{
				return View(wniosek);
			}

			_context.WnioskiEgzaminKomisyjny.Add(wniosek);
			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Details(int id)
		{
			var wniosek = await _context.WnioskiEgzaminKomisyjny
				.FirstOrDefaultAsync(w => w.Id == id);

			if (wniosek == null)
			{
				return NotFound();
			}

			return View(wniosek);
		}
	}
}