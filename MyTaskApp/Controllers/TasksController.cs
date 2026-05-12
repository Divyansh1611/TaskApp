using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyTaskApp.Data;
using MyTaskApp.Helpers;
using MyTaskApp.Models;
using MyTaskApp.Models.ViewModel;

namespace MyTaskApp.Controllers;

public class TasksController : Controller
{
    // ─────────────────────────────────────────
    // DI — AppDbContext inject ho raha hai
    // ─────────────────────────────────────────
    private readonly AppDbContext _db;

    public TasksController(AppDbContext db)
    {
        _db = db;
    }

    // ─────────────────────────────────────────
    // Helper — Session se LoggedIn UserId nikalo
    // int? → nullable — nahi mila toh null
    // ─────────────────────────────────────────
    private int? LoggedInUserId => SessionHelper.GetUserId(HttpContext.Session);

    // ─────────────────────────────────────────
    // Guard — Logged in nahi hai toh Login pe bhejo
    // Har action mein yeh check hoga
    // ─────────────────────────────────────────
    private IActionResult? RequireLogin()
    {
        if (!SessionHelper.IsLoggedIn(HttpContext.Session))
            return RedirectToAction("Login", "Auth");

        return null; // null matlab — logged in hai, aage jao
    }

    // ═════════════════════════════════════════
    // INDEX — Saari Tasks Dikhao
    // GET: /Tasks
    // ═════════════════════════════════════════
    public async Task<IActionResult> Index(string? filter)
    {
        // Guard check
        var redirect = RequireLogin();
        if (redirect != null) return redirect;

        var userId = LoggedInUserId!.Value;

        // Sirf is user ki tasks fetch karo
        // Doosre user ki tasks nahi dikhni chahiye!
        var query = _db.Tasks
            .Where(t => t.UserId == userId);

        // Filter apply karo
        query = filter switch
        {
            "completed" => query.Where(t => t.IsCompleted),
            "pending" => query.Where(t => !t.IsCompleted),
            "high" => query.Where(t => t.Priority == Priority.High),
            _ => query  // Default — sab dikhao
        };

        // Sort karo
        var tasks = await query
            .OrderBy(t => t.IsCompleted)   // Incomplete pehle
            .ThenBy(t => t.DueDate)        // Due date ke hisaab se
            .ToListAsync();

        // ViewBag — View mein extra data bhejo
        ViewBag.Filter = filter ?? "all";
        ViewBag.UserName = SessionHelper.GetUserName(HttpContext.Session);

        // Stats — Dashboard ke liye
        ViewBag.TotalTasks = await _db.Tasks
            .CountAsync(t => t.UserId == userId);
        ViewBag.CompletedTasks = await _db.Tasks
            .CountAsync(t => t.UserId == userId && t.IsCompleted);
        ViewBag.PendingTasks = await _db.Tasks
            .CountAsync(t => t.UserId == userId && !t.IsCompleted);

        return View(tasks);
    }

    // ═════════════════════════════════════════
    // CREATE — GET
    // GET: /Tasks/Create
    // Sirf form dikhao
    // ═════════════════════════════════════════
    [HttpGet]
    public IActionResult Create()
    {
        var redirect = RequireLogin();
        if (redirect != null) return redirect;

        // Default values ke saath form do
        return View(new TaskViewModel
        {
            DueDate = DateTime.Today.AddDays(1)
        });
    }

    // ═════════════════════════════════════════
    // CREATE — POST
    // POST: /Tasks/Create
    // Task save karo DB mein
    // ═════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskViewModel model)
    {
        var redirect = RequireLogin();
        if (redirect != null) return redirect;

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var task = new TaskItem
            {
                Title = model.Title,
                Description = model.Description,
                Priority = model.Priority,
                DueDate = model.DueDate,
                UserId = LoggedInUserId!.Value, // Session se user ID
                CreatedAt = DateTime.UtcNow
            };

            _db.Tasks.Add(task);
            int rowsAffected = await _db.SaveChangesAsync();

            if (rowsAffected > 0)
            {
                TempData["Success"] = "Task ban gayi!";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Task save nahi hui!");
                return View(model);
            }
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Kuch galat ho gaya!");
            return View(model);
        }
    }

    // ═════════════════════════════════════════
    // EDIT — GET
    // GET: /Tasks/Edit/5
    // Edit form dikhao
    // ═════════════════════════════════════════
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var redirect = RequireLogin();
        if (redirect != null) return redirect;

        // Sirf APNI task edit kar sakta hai!
        // UserId check karo — doosre ki task nahi
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == id
                               && t.UserId == LoggedInUserId!.Value);

        // Task nahi mili ya doosre ki task hai
        if (task == null)
            return NotFound();

        // Task data → ViewModel mein daalo
        var model = new TaskViewModel
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            DueDate = task.DueDate
        };

        return View(model);
    }

    // ═════════════════════════════════════════
    // EDIT — POST
    // POST: /Tasks/Edit/5
    // Task update karo
    // ═════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TaskViewModel model)
    {
        var redirect = RequireLogin();
        if (redirect != null) return redirect;

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            // Sirf APNI task update kar sakta hai
            var task = await _db.Tasks
                .FirstOrDefaultAsync(t => t.Id == id
                                   && t.UserId == LoggedInUserId!.Value);

            if (task == null)
                return NotFound();

            // Values update karo
            task.Title = model.Title;
            task.Description = model.Description;
            task.Priority = model.Priority;
            task.DueDate = model.DueDate;

            // SaveChanges → UPDATE query chalegi
            int rowsAffected = await _db.SaveChangesAsync();

            if (rowsAffected > 0)
            {
                TempData["Success"] = "Task update ho gayi!";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Update nahi hua!");
                return View(model);
            }
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Kuch galat ho gaya!");
            return View(model);
        }
    }

    // ═════════════════════════════════════════
    // TOGGLE COMPLETE
    // POST: /Tasks/ToggleComplete/5
    // Complete ↔ Incomplete switch karo
    // ═════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleComplete(int id)
    {
        var redirect = RequireLogin();
        if (redirect != null) return redirect;

        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == id
                               && t.UserId == LoggedInUserId!.Value);

        if (task == null)
            return NotFound();

        // Toggle — true → false, false → true
        task.IsCompleted = !task.IsCompleted;
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // ═════════════════════════════════════════
    // DELETE
    // POST: /Tasks/Delete/5
    // Task delete karo
    // ═════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var redirect = RequireLogin();
        if (redirect != null) return redirect;

        try
        {
            // Sirf APNI task delete kar sakta hai
            var task = await _db.Tasks
                .FirstOrDefaultAsync(t => t.Id == id
                                   && t.UserId == LoggedInUserId!.Value);

            if (task == null)
                return NotFound();

            _db.Tasks.Remove(task);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Task delete ho gayi!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Delete nahi hua — dobara try karo!";
            return RedirectToAction(nameof(Index));
        }
    }
}