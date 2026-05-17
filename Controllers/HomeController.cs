using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ticket15N.DAL;
using Ticket15N.Models;

namespace Ticket15N.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            //    if (!_context.Members.Any())
            //    {
            //        _context.Members.Add(new Member() { FullName = "Jenny Green", Job = "Security Agent", Img = "speakers-img1.jpg" });
            //        _context.Members.Add(new Member() { FullName = "Alex Smith", Job = "Developer", Img = "speakers-img2.jpg" });


            //        _context.SaveChanges();
            //    }

            //    List<Member> members = _context.Members.ToList();

            return View(_context.Members.ToList());
        
 
        }
    }
}
