using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessClubApp.Entities
{
    [Table("Visits")]
    public class Visit
    {
        [Key]
        public int Id { get; internal set; }

        [Column(TypeName = "timestamp without time zone")]
        public DateTime VisitDate { get; internal set; }

        [ForeignKey(nameof(Membership))]
        public int MembershipId { get; internal set; }
        public Membership? Membership { get; internal set; }

        [ForeignKey(nameof(Class))]
        public int ClassId { get; internal set; }
        public Class? Class { get; internal set; }

        [ForeignKey(nameof(Client))]
        public int ClientId { get; internal set; }
        public Client? Client { get; internal set; }

        [ForeignKey(nameof(Trainer))]
        public int TrainerId { get; internal set; }
        public Trainer? Trainer { get; internal set; }

        public Visit() { }

        public static Visit CreateOperation(int id, DateTime visitDate, int membershipId, int classId, int clientId, int trainerId) =>
            new() { Id = id, VisitDate = visitDate, MembershipId = membershipId, ClassId = classId, ClientId = clientId, TrainerId = trainerId };
    }
}