using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseStatsVIewModel
    {
        [Display(Name = "Ćwiczenie")]
        public string ExerciseName { get; set; }

        [Display(Name = "Liczba treningów")]
        public int TimesPerformed { get; set; }

        [Display(Name = "Łącznie powtórzeń")]
        public int TotalReps { get; set; } 

        [Display(Name = "Średnie obciążenie")]
        public double AvgWeight { get; set; }

        [Display(Name = "Maksymalne obciążenie")]
        public double MaxWeight { get; set; }
    }
}
