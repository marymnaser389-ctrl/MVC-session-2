using Microsoft.AspNetCore.Mvc;
using MVC_session_2.Models;
using MVC_session_2.MyGymDbContext;

namespace MVC_session_2.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext _context;

        public PlanController(GymDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Plan> plans = _context.Plans.ToList();

            return View(plans);
        }
    }
}