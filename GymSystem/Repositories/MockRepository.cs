using MVC_session_2.Models;
using MVC_session_2.Repositories.Interfaces;
namespace MVC_session_2.Repositories.Classes
{
    public class MockRepository : IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllPlanAsync(CancellationToken ct = default)
        {
            IEnumerable<Plan> plans = new List<Plan>
            {
                new Plan(), // املي الـ Properties بأي داتا تجريبية
                new Plan()
            };

            return Task.FromResult(plans);
        }
    }
}