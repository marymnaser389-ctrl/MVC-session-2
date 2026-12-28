namespace MVC_session_2.Models
{
    using System.ComponentModel.DataAnnotations.Schema;

    public class Membership : BaseEntity
    {
        public int MemberId { get; set; }
        public Member Member { get; set; } = default!;
        public int PlanId { get; set; }
        public Plan Plan { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        [NotMapped] public bool IsActive => EndDate > DateTime.Now;
        [NotMapped] public string Status => IsActive ? "Active" : "Expired";
    }
}
