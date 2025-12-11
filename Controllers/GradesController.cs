using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EExamSystem.Data;
using EExamSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EExamSystem.Controllers
{
    [Authorize]
    public class GradesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _hostEnvironment;

        public GradesController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _userManager = userManager;
            _hostEnvironment = hostEnvironment;
        }

        // GET: Grades/Index (Teacher sees exams they can grade)
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
            if (teacher == null) return NotFound();

            var exams = await _context.Exams
                .Include(e => e.Course)
                .Where(e => e.Course.TeacherId == teacher.TeacherId)
                .ToListAsync();

            return View(exams);
        }

        // GET: Grades/GradeExam/5 (Teacher grades students for this exam)
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GradeExam(int? id)
        {
            if (id == null) return NotFound();

            var exam = await _context.Exams
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.ExamId == id);
            
            if (exam == null) return NotFound();

            // Get students enrolled in the course
            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Where(e => e.CourseId == exam.CourseId)
                .ToListAsync();
            
            // Get existing grades
            var grades = await _context.Grades
                .Where(g => g.ExamId == id)
                .ToListAsync();

            ViewBag.Exam = exam;
            ViewBag.Enrollments = enrollments;
            ViewBag.Grades = grades;

            return View();
        }

        // POST: Grades/Assign
        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Assign(int examId, int studentId, decimal? score)
        {
            var grade = await _context.Grades
                .FirstOrDefaultAsync(g => g.ExamId == examId && g.StudentId == studentId);

            if (grade == null)
            {
                grade = new Grade
                {
                    ExamId = examId,
                    StudentId = studentId,
                    Score = score
                };
                _context.Add(grade);
            }
            else
            {
                grade.Score = score;
                _context.Update(grade);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(GradeExam), new { id = examId });
        }

        // GET: Grades/MyGrades (Student sees their own grades)
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MyGrades()
        {
            var userId = _userManager.GetUserId(User);
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            
            if (student == null) return NotFound("Student profile not found.");

            var grades = await _context.Grades
                .Include(g => g.Exam)
                    .ThenInclude(e => e.Course)
                .Where(g => g.StudentId == student.StudentId)
                .ToListAsync();

            return View(grades);
        }

        public async Task<IActionResult> DownloadSubmission(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return NotFound();
            
            // In a real app, verify that the teacher has access to this file
            string path = Path.Combine(_hostEnvironment.WebRootPath, "uploads/submissions", fileName);
            if (!System.IO.File.Exists(path)) return NotFound();

            byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(path);
            return File(fileBytes, "application/pdf", fileName);
        }
    }
}
