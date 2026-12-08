using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FitnessClubApp.Enums;

namespace FitnessClubApp.Entities
{
    [Table("Classes")]
    public class Class
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        public int MaxParticipants { get; internal set; }

        [ForeignKey(nameof(Trainer))]
        public int TrainerId { get; internal set; }
        public Trainer? Trainer { get; internal set; }

        public ClubZone Zone { get; internal set; }

        public List<Visit> Visits { get; internal set; } = new();
        public List<ClientClass> ClientClasses { get; internal set; } = new();

        public Class() { }
        public override string ToString() => $"{Zone} (Тренер: {Trainer?.FullName})";

        public static Class CreateEntity(int id, int maxParticipants, int trainerId, ClubZone zone) =>
            new() { Id = id, MaxParticipants = maxParticipants, TrainerId = trainerId, Zone = zone };
    }
}