using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessClubApp.Entities
{
    [Table("Clients")]
    public class Client
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [MaxLength(150)]
        public string FullName { get; internal set; } = string.Empty;

        public List<Membership> Memberships { get; internal set; } = new();
        public List<Visit> Visits { get; internal set; } = new();
        public List<ClientClass> ClientClasses { get; internal set; } = new();

        public Client() { }
        public override string ToString() => FullName;

        public static Client CreateEntity(int id, string fullName) =>
            new() { Id = id, FullName = fullName ?? string.Empty };
    }
}