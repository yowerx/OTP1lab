using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessClubApp.Entities
{
    [Table("ClientClasses")]
    public class ClientClass
    {
        [Key]
        public int Id { get; internal set; }

        [ForeignKey(nameof(Client))]
        public int ClientId { get; internal set; }
        public Client? Client { get; internal set; }

        [ForeignKey(nameof(Class))]
        public int ClassId { get; internal set; }
        public Class? Class { get; internal set; }

        [Column(TypeName = "timestamp without time zone")]
        public DateTime EnrolledAt { get; internal set; } = DateTime.Now;

        public ClientClass() { }

        public static ClientClass Create(int clientId, int classId) =>
            new() { ClientId = clientId, ClassId = classId, EnrolledAt = DateTime.Now };
    }
}