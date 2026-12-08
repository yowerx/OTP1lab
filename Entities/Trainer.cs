using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessClubApp.Entities
{
    [Table("Trainers")]
    public class Trainer
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [MaxLength(150)]
        public string FullName { get; internal set; } = string.Empty;

        public List<Class> Classes { get; internal set; } = new();
        public List<Visit> Visits { get; internal set; } = new();

        public Trainer() { }
        public override string ToString() => FullName;

        public static Trainer CreateEntity(int id, string fullName) =>
            new() { Id = id, FullName = fullName ?? string.Empty };
    }
}