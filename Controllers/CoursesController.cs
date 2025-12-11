using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EExamSystem.Data;
using EExamSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;

namespace EExamSystem.Controllers
{
    [Authorize]
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CoursesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Courses
        public async Task<IActionResult> Index(string searchString)
        {
            var courses = _context.Courses.Include(c => c.Department).Include(c => c.Teacher).AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                courses = courses.Where(s => s.CourseName.Contains(searchString) 
                                       || s.Department.DepartmentName.Contains(searchString)
                                       || s.Teacher.Name.Contains(searchString)
                                       || s.Teacher.Surname.Contains(searchString));
            }
            
            ViewData["CurrentFilter"] = searchString;
            return View(await courses.ToListAsync());
        }

        // GET: Courses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Teacher)
                .FirstOrDefaultAsync(m => m.CourseId == id);
            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // GET: Courses/Create
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Create()
        {
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentName");

            if (User.IsInRole("Teacher"))
            {
               var userId = _userManager.GetUserId(User);
               var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
               if (teacher != null) 
               {
                   // Create a list with ONLY the current teacher, selected by default
                   ViewData["TeacherId"] = new SelectList(_context.Teachers.Where(t => t.TeacherId == teacher.TeacherId), "TeacherId", "Name", teacher.TeacherId);
               }
               else 
               {
                    // Fallback or error if Teacher profile not found
                    ViewData["TeacherId"] = new SelectList(_context.Teachers, "TeacherId", "Name");
               }
            }
            else 
            {
                ViewData["TeacherId"] = new SelectList(_context.Teachers, "TeacherId", "Name");
            }

            return View();
        }

        // POST: Courses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Create([Bind("CourseId,CourseName,DepartmentId,TeacherId")] Course course)
        {
            // Remove navigation properties from validation
            ModelState.Remove("Department");
            ModelState.Remove("Teacher");
            
            if (User.IsInRole("Teacher"))
            {
                var userId = _userManager.GetUserId(User);
                var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
                if (teacher != null)
                {
                    course.TeacherId = teacher.TeacherId;
                    // Remove "TeacherId" from ModelState errors because we just set it manually
                    ModelState.Remove("TeacherId"); 
                }
            }

            if (ModelState.IsValid)
            {
                _context.Add(course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", course.DepartmentId);
            ViewData["TeacherId"] = new SelectList(_context.Teachers, "TeacherId", "Name", course.TeacherId);
            return View(course);
        }

        // GET: Courses/Edit/5
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", course.DepartmentId);
            ViewData["TeacherId"] = new SelectList(_context.Teachers, "TeacherId", "Name", course.TeacherId);
            return View(course);
        }

        // POST: Courses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Edit(int id, [Bind("CourseId,CourseName,DepartmentId,TeacherId")] Course course)
        {
            if (id != course.CourseId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(course);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CourseExists(course.CourseId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", course.DepartmentId);
            ViewData["TeacherId"] = new SelectList(_context.Teachers, "TeacherId", "Name", course.TeacherId);
            return View(course);
        }

        // GET: Courses/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Teacher)
                .FirstOrDefaultAsync(m => m.CourseId == id);
            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                 _context.Courses.Remove(course);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Courses/EnrolledStudents/5
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> EnrolledStudents(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses
                .Include(c => c.Teacher)
                .FirstOrDefaultAsync(m => m.CourseId == id);

            if (course == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Teacher"))
            {
                var userId = _userManager.GetUserId(User);
                // If the course has no teacher assigned or different teacher, forbid access
                if (course.Teacher == null || course.Teacher.UserId != userId)
                {
                     return Forbid();
                }
            }

            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .ThenInclude(s => s.Department)
                .Where(e => e.CourseId == id)
                .ToListAsync();

            ViewData["CourseName"] = course.CourseName;
            ViewData["CourseId"] = course.CourseId;
            return View(enrollments);
        }

        private bool CourseExists(int id)
        {
            return _context.Courses.Any(e => e.CourseId == id);
        }
    }
}
