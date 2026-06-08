using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation6.DAL.Contexts;
using Simulation6.Models;

namespace Simulation6.Controlllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
           _db = db;
        }

        public async Task<IActionResult> Index()
        {

            List<Member> members = await _db.Members.Include(m => m.Position).ToListAsync();
            return View(members);
        }
    }
}
