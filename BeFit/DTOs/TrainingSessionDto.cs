using System.ComponentModel.DataAnnotations;

namespace BeFit.Models.DTOs
{
    public class TrainingSessionDto
    {
        [Display(Name = "Początek treningu")]
        public DateTime StartDateTime { get; set; } = DateTime.Now;

        [Display(Name = "Koniec treningu")]
        public DateTime EndDateTime { get; set; } = DateTime.Now.AddHours(1);
    }
}