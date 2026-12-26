using static System.Collections.Specialized.BitVector32;

namespace MVC_session_2.Models
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialities Specialities { get; set; }
        public ICollection<Session> TrainerSessions { get; set; } = new List<Session>();
    }
}
