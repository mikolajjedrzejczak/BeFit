using System.ComponentModel.DataAnnotations;

namespace BeFit.Models.DTOs
{
    public class ExerciseEntryDto
    {
        public double Weight { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }

        public int TrainingSessionId { get; set; }
        public int ExerciseTypeId { get; set; }
    }
}