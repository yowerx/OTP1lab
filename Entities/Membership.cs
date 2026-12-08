using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessClubApp.Entities
{
    [Table("Memberships")]
    public class Membership
    {
        [Key]
        public int Id { get; internal set; }

        [Column(TypeName = "timestamp without time zone")]
        public DateTime StartDate { get; internal set; }

        [Column(TypeName = "timestamp without time zone")]
        public DateTime EndDate { get; internal set; }

        [ForeignKey(nameof(Client))]
        public int ClientId { get; internal set; }
        public Client? Client { get; internal set; }

        [ForeignKey(nameof(MembershipType))]
        public int MembershipTypeId { get; internal set; }
        public MembershipType? MembershipType { get; internal set; }

        public List<Visit> Visits { get; internal set; } = new();

        public Membership() { }

        public static Membership CreateOperation(int id, DateTime startDate, DateTime endDate, int clientId, int membershipTypeId) =>
            new() { Id = id, StartDate = startDate, EndDate = endDate, ClientId = clientId, MembershipTypeId = membershipTypeId };
    }
}