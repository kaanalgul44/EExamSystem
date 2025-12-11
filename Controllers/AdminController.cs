using EExamSystem.Data;
using EExamSystem.Models;
using EExamSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EExamSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public AdminController(UserManager<IdentityUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // GET: Admin/Index - Dashboard
        public IActionResult Index()
        {
            return View();
        }

        // GET: Admin/Students - List all students
        public async Task<IActionResult> Students()
        {
            var students = await _context.Students
                .Include(s => s.Department)
                .ToListAsync();
            return View(students);
        }

        // GET: Admin/Teachers - List all teachers
        public async Task<IActionResult> Teachers()
        {
            var teachers = await _context.Teachers
                .Include(t => t.Department)
                .ToListAsync();
            return View(teachers);
        }

        // GET: Admin/CreateStudent
        public async Task<IActionResult> CreateStudent()
        {
            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View();
        }

        // POST: Admin/CreateStudent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStudent(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser { UserName = model.Email, Email = model.Email };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Student");

                    var student = new Student
                    {
                        UserId = user.Id,
                        Name = model.FirstName,
                        Surname = model.LastName,
                        DepartmentId = model.DepartmentId,
                        AverageGrade = 0
                    };
                    _context.Students.Add(student);
                    await _context.SaveChangesAsync();

                    TempData["Message"] = "Student created successfully!";
                    return RedirectToAction(nameof(Students));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View(model);
        }

        // GET: Admin/CreateTeacher
        public async Task<IActionResult> CreateTeacher()
        {
            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View();
        }

        // POST: Admin/CreateTeacher
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTeacher(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser { UserName = model.Email, Email = model.Email };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Teacher");

                    var teacher = new Teacher
                    {
                        UserId = user.Id,
                        Name = model.FirstName,
                        Surname = model.LastName,
                        DepartmentId = model.DepartmentId
                    };
                    _context.Teachers.Add(teacher);
                    await _context.SaveChangesAsync();

                    TempData["Message"] = "Teacher created successfully!";
                    return RedirectToAction(nameof(Teachers));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View(model);
        }

        // POST: Admin/DeleteStudent/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                // Delete associated IdentityUser
                var user = await _userManager.FindByIdAsync(student.UserId);
                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                }

                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Student deleted successfully!";
            }

            return RedirectToAction(nameof(Students));
        }

        // POST: Admin/DeleteTeacher/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher != null)
            {
                // Delete associated IdentityUser
                var user = await _userManager.FindByIdAsync(teacher.UserId);
                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                }

                _context.Teachers.Remove(teacher);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Teacher deleted successfully!";
            }

            return RedirectToAction(nameof(Teachers));
        }

        // GET: Admin/TeacherAppeals - List pending teacher applications
        public async Task<IActionResult> TeacherAppeals()
        {
            var pendingTeachers = await _context.Teachers
                .Include(t => t.Department)
                .Where(t => !t.IsApproved)
                .ToListAsync();
            return View(pendingTeachers);
        }

        // POST: Admin/ApproveTeacher/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveTeacher(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher != null)
            {
                teacher.IsApproved = true;
                _context.Update(teacher);
                await _context.SaveChangesAsync();
                TempData["Message"] = $"Teacher {teacher.Name} {teacher.Surname} has been approved!";
            }

            return RedirectToAction(nameof(TeacherAppeals));
        }

        // POST: Admin/RejectTeacher/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectTeacher(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher != null)
            {
                // Delete associated IdentityUser
                var user = await _userManager.FindByIdAsync(teacher.UserId);
                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                }

                _context.Teachers.Remove(teacher);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Teacher application rejected and removed.";
            }

            return RedirectToAction(nameof(TeacherAppeals));
        }
    }
}
