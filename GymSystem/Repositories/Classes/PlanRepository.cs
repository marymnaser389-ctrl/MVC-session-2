using Microsoft.EntityFrameworkCore;
using MVC_session_2.Models;
using MVC_session_2.MyGymDbContext;
using MVC_session_2.Repositories.Interfaces;

namespace MVC_session_2.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _context;

        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Plan>> GetAllPlanAsync(CancellationToken ct = default)
        {
            return await _context.Plans.AsNoTracking().ToListAsync(ct);
        }
    }
}