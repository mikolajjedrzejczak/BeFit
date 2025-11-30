using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeFit.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var cutoffDate = DateTime.Now.AddDays(-28);

            var stats = await _context.ExerciseTypes
                .Select(type => new ExerciseStatsVIewModel
                {
                    ExerciseName = type.Name,


                    TimesPerformed = type.ExerciseEntries
                        .Count(e => e.TrainingSession.StartDateTime >= cutoffDate
                                    && e.UserId == userId),

                    TotalReps = type.ExerciseEntries
                        .Where(e => e.TrainingSession.StartDateTime >= cutoffDate
                                    && e.UserId == userId)
                        .Sum(e => e.Sets * e.Reps),

                    AvgWeight = type.ExerciseEntries
                        .Where(e => e.TrainingSession.StartDateTime >= cutoffDate
                                    && e.UserId == userId)
                        .Average(e => (double?)e.Weight) ?? 0,

                    MaxWeight = type.ExerciseEntries
                        .Where(e => e.TrainingSession.StartDateTime >= cutoffDate
                                    && e.UserId == userId)
                        .Max(e => (double?)e.Weight) ?? 0
                })
                .ToListAsync();

            return View(stats);
        }
    }
}