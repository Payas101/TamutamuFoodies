using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;        // ← Add this line
using TamutamuFoodies.Data;
using TamutamuFoodies.Models;

namespace TamutamuFoodies.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Menu()
        {
            var menuItems = _context.MenuItems
                .Include(m => m.Category)
                .ToList();

            return View(menuItems);
        }
    }
}