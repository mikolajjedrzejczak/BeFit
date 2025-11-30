using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using BeFit.Models.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace BeFit.Controllers
{
    [Authorize]
    public class ExerciseEntriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExerciseEntriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }


        // GET: ExerciseEntries
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var entries = _context.ExerciseEntries
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSession)
                .Where(e => e.UserId == userId);

            return View(await entries.ToListAsync());
        }

        // GET: ExerciseEntries/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetUserId();
            var exerciseEntry = await _context.ExerciseEntries
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (exerciseEntry == null) return NotFound();

            return View(exerciseEntry);
        }

        // GET: ExerciseEntries/Create
        public IActionResult Create()
        {
            var userId = GetUserId();

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");

            ViewData["TrainingSessionId"] = new SelectList(
                _context.TrainingSessions.Where(s => s.UserId == userId).OrderByDescending(s => s.StartDateTime),
                "Id", "StartDateTime");

            return View();
        }

        // POST: ExerciseEntries/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExerciseEntryDto exerciseEntryDto)
        {
            if (ModelState.IsValid)
            {
                var userId = GetUserId();

                var sessionExists = await _context.TrainingSessions.AnyAsync(s => s.Id == exerciseEntryDto.TrainingSessionId && s.UserId == userId);
                if (!sessionExists)
                {
                    return Unauthorized();
                }

                var exerciseEntry = new ExerciseEntry
                {
                    Weight = exerciseEntryDto.Weight,
                    Sets = exerciseEntryDto.Sets,
                    Reps = exerciseEntryDto.Reps,
                    TrainingSessionId = exerciseEntryDto.TrainingSessionId,
                    ExerciseTypeId = exerciseEntryDto.ExerciseTypeId,
                    UserId = userId
                };

                _context.Add(exerciseEntry);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var uid = GetUserId();
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", exerciseEntryDto.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions.Where(s => s.UserId == uid), "Id", "StartDateTime", exerciseEntryDto.TrainingSessionId);

            return View(exerciseEntryDto);
        }

        // GET: ExerciseEntries/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetUserId();
            var exerciseEntry = await _context.ExerciseEntries
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);

            if (exerciseEntry == null) return NotFound();

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", exerciseEntry.ExerciseTypeId);
            // Filtrowana lista sesji
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions.Where(s => s.UserId == userId), "Id", "StartDateTime", exerciseEntry.TrainingSessionId);
            return View(exerciseEntry);
        }

        // POST: ExerciseEntries/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Weight,Sets,Reps,TrainingSessionId,ExerciseTypeId")] ExerciseEntry exerciseEntry)
        {
            if (id != exerciseEntry.Id) return NotFound();

            var userId = GetUserId();

            var existingEntry = await _context.ExerciseEntries.AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);

            if (existingEntry == null) return NotFound();

            ModelState.Remove("TrainingSession");
            ModelState.Remove("ExerciseType");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                try
                {
                    exerciseEntry.UserId = userId;
                    _context.Update(exerciseEntry);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExerciseEntryExists(exerciseEntry.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", exerciseEntry.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions.Where(s => s.UserId == userId), "Id", "StartDateTime", exerciseEntry.TrainingSessionId);
            return View(exerciseEntry);
        }

        // GET: ExerciseEntries/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetUserId();
            var exerciseEntry = await _context.ExerciseEntries
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (exerciseEntry == null) return NotFound();

            return View(exerciseEntry);
        }

        // POST: ExerciseEntries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = GetUserId();
            var exerciseEntry = await _context.ExerciseEntries
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (exerciseEntry != null)
            {
                _context.ExerciseEntries.Remove(exerciseEntry);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ExerciseEntryExists(int id)
        {
            var userId = GetUserId();
            return _context.ExerciseEntries.Any(e => e.Id == id && e.UserId == userId);
        }
    }
}
