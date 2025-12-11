using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EExamSystem.Data;
using EExamSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace EExamSystem.Controllers
{
    [Authorize]
    public class AttendancesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AttendancesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Attendances/Index (Teacher sees courses to take attendance)
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
            if (teacher == null) return NotFound();

            var courses = await _context.Courses
                .Include(c => c.Department)
                .Where(c => c.TeacherId == teacher.TeacherId)
                .ToListAsync();

            return View(courses);
        }

        // GET: Attendances/Take/5 (Teacher takes attendance for course)
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Take(int? id)
        {
            if (id == null) return NotFound();

            var course = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Teacher)
                .FirstOrDefaultAsync(c => c.CourseId == id);
            if (course == null) return NotFound();

            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Where(e => e.CourseId == id)
                .ToListAsync();

            var attendances = await _context.Attendances
                .Where(a => a.CourseId == id)
                .ToListAsync();

            ViewBag.Course = course;
            ViewBag.Enrollments = enrollments;
            ViewBag.Attendances = attendances;

            return View();
        }

        // POST: Attendances/Save
        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Save(int courseId, int studentId, int attendedClasses, int totalClasses)
        {
             var attendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.CourseId == courseId && a.StudentId == studentId);

            if (attendance == null)
            {
                attendance = new Attendance
                {
                    CourseId = courseId,
                    StudentId = studentId,
                    AttendedClasses = attendedClasses,
                    TotalClasses = totalClasses,
                    Timestamp = DateTime.Now
                };
                _context.Add(attendance);
            }
            else
            {
                attendance.AttendedClasses = attendedClasses;
                attendance.TotalClasses = totalClasses;
                attendance.Timestamp = DateTime.Now;
                _context.Update(attendance);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Take), new { id = courseId });
        }

        // GET: Attendances/MyAttendance (Student sees their own attendance)
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MyAttendance()
        {
            var userId = _userManager.GetUserId(User);
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            
            if (student == null) return NotFound("Student profile not found.");

            var attendances = await _context.Attendances
                .Include(a => a.Course)
                .Where(a => a.StudentId == student.StudentId)
                .OrderBy(a => a.Course.CourseName)
                .ToListAsync();

            return View(attendances);
        }
    }
}
