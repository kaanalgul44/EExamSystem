using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EExamSystem.Data;
using EExamSystem.Models;
using Microsoft.AspNetCore.Identity;

namespace EExamSystem.Controllers
{
    [Authorize(Roles = "Student")]
    public class EnrollmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EnrollmentsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Enrollments (My Courses)
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            
            if (student == null) return NotFound("Student profile not found.");

            var enrollments = _context.Enrollments
                .Include(e => e.Course)
                    .ThenInclude(c => c.Teacher)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Department)
                .Where(e => e.StudentId == student.StudentId);

            return View(await enrollments.ToListAsync());
        }

        // GET: Enrollments/Available (Courses available to enroll)
        public async Task<IActionResult> Available(string searchString)
        {
            var userId = _userManager.GetUserId(User);
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null) return NotFound("Student profile not found.");

            // distinct courses student is NOT enrolled in, matching their department? 
            // Or allow crossing departments? Assuming same department for now, or all.
            // Let's allow all for now but show department.

            var myCourseIds = await _context.Enrollments
                .Where(e => e.StudentId == student.StudentId)
                .Select(e => e.CourseId)
                .ToListAsync();

            var courses = _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Teacher)
                .Where(c => !myCourseIds.Contains(c.CourseId));

             if (!String.IsNullOrEmpty(searchString))
            {
                courses = courses.Where(s => s.CourseName.Contains(searchString) 
                                       || s.Department.DepartmentName.Contains(searchString));
            }

            ViewData["CurrentFilter"] = searchString;

            return View(await courses.ToListAsync());
        }

        // POST: Enrollments/Enroll/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int id)
        {
            var userId = _userManager.GetUserId(User);
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null) return NotFound();

            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            var existing = await _context.Enrollments
                .AnyAsync(e => e.StudentId == student.StudentId && e.CourseId == id);

            if (!existing)
            {
                var enrollment = new Enrollment
                {
                    StudentId = student.StudentId,
                    CourseId = id
                };
                _context.Add(enrollment);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
