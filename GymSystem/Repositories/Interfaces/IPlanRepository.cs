using MVC_session_2.Models;

namespace MVC_session_2.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlanAsync(CancellationToken ct = default);
    }
}