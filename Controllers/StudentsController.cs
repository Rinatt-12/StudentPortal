using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortal.Data;

namespace StudentPortal.Controllers;

[Authorize] // барлық әрекет: тек аутентификациядан өткендерге
public class StudentsController : Controller
{
    private readonly AppDbContext _db;
    public StudentsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index() => View(await _db.Students.AsNoTracking().ToListAsync());

    // Тек Admin. Батырманы жасыру жеткіліксіз, сервер де тексереді
    [HttpPost, Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await _db.Students.FindAsync(id);
        if (s is not null) { _db.Students.Remove(s); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
