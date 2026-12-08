using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FitnessClubApp.Enums;

namespace FitnessClubApp.Entities
{
    [Table("MembershipTypes")]
    public class MembershipType
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; internal set; } = string.Empty;

        [Column(TypeName = "numeric(10,2)")]
        public decimal Price { get; internal set; }

        public MembershipPeriod Period { get; internal set; }
        public ClubZone AvailableZones { get; internal set; }

        public List<Membership> Memberships { get; internal set; } = new();

        public MembershipType() { }
        public override string ToString() => Name;

        public static MembershipType CreateEntity(int id, string name, decimal price, MembershipPeriod period, ClubZone availableZones) =>
            new() { Id = id, Name = name ?? string.Empty, Price = price, Period = period, AvailableZones = availableZones };
    }
}