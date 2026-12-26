namespace MVC_session_2.Models
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }
        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }

}
