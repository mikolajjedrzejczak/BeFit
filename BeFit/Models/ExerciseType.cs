using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa ćwiczenia jest wymagana")]
        [StringLength(50, ErrorMessage = "Nazwa ćwiczenia nie może być dłuższa niż 50 znaków")]
        [Display(Name = "Nazwa ćwiczenia")]
        public string Name { get; set; }   
        public virtual ICollection<ExerciseEntry>? ExerciseEntries { get; set; }
    }
}