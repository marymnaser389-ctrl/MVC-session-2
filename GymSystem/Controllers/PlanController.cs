using Microsoft.AspNetCore.Mvc;
using MVC_session_2.Repositories.Interfaces;

namespace MVC_session_2.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepository;

        public PlanController(IPlanRepository repository)
        {
            planRepository = repository;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await planRepository.GetAllPlanAsync();
            return View(plans);
        }
    }
}