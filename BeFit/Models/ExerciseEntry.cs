using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeFit.Models
{
    public class ExerciseEntry
    {
        public int Id { get; set; }

        [Display(Name = "Obciążenie (kg)")]
        public double Weight { get; set; }

        [Display(Name = "Liczba serii")]
        public int Sets { get; set; }

        [Display(Name = "Liczba powtórzeń")]
        public int Reps { get; set; }

        public string UserId { get; set; }
        public virtual ApplicationUser? User { get; set; }

        [Required]
        [Display(Name = "Data treningu")]
        public int TrainingSessionId { get; set; }

        [ForeignKey("TrainingSessionId")]
        public virtual TrainingSession? TrainingSession { get; set; }

        [Required]
        [Display(Name = "Wybierz ćwiczenie")]
        public int ExerciseTypeId { get; set; }

        [ForeignKey("ExerciseTypeId")]
        public virtual ExerciseType? ExerciseType { get; set; }
    }
}