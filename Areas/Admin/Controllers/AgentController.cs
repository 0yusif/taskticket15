using Microsoft.AspNetCore.Mvc;
using Ticket15N.DAL;

namespace Ticket15N.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AgentController : Controller
    {
        private readonly AppDbContext _context;

        public AgentController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.Members.ToList());
        }
    }
}
