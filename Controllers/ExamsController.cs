using System;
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
    public class ExamsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _hostEnvironment;

        public ExamsController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _userManager = userManager;
            _hostEnvironment = hostEnvironment;
        }

        // GET: Exams
        public async Task<IActionResult> Index()
        {
            // If Teacher, show only exams for their courses
            if (User.IsInRole("Teacher"))
            {
               var userId = _userManager.GetUserId(User);
               var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
               if (teacher != null)
               {
                   var exams = _context.Exams.Include(e => e.Course).Where(e => e.Course.TeacherId == teacher.TeacherId);
                   return View(await exams.ToListAsync());
               }
            }
            // Admin sees all?
            return View(await _context.Exams.Include(e => e.Course).ToListAsync());
        }

        // GET: Exams/Create
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> Create()
        {
             if (User.IsInRole("Teacher"))
            {
               var userId = _userManager.GetUserId(User);
               var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
               if (teacher != null)
               {
                    ViewData["CourseId"] = new SelectList(_context.Courses.Where(c => c.TeacherId == teacher.TeacherId), "CourseId", "CourseName");
                    return View();
               }
            }
            
            ViewData["CourseId"] = new SelectList(_context.Courses, "CourseId", "CourseName");
            return View();
        }

        // POST: Exams/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> Create([Bind("ExamId,ExamName,ExamDate,Deadline,CourseId")] Exam exam, IFormFile? examFile)
        {
            // Remove navigation properties from validation
            ModelState.Remove("Course");
            
            if (ModelState.IsValid)
            {
                if (examFile != null)
                {
                     string wwwRootPath = _hostEnvironment.WebRootPath;
                     string fileName = Path.GetFileNameWithoutExtension(examFile.FileName);
                     string extension = Path.GetExtension(examFile.FileName);
                     fileName = fileName + DateTime.Now.ToString("yymmssfff") + extension;
                     string path = Path.Combine(wwwRootPath + "/uploads/exams/", fileName);

                     // Ensure directory exists
                     Directory.CreateDirectory(Path.Combine(wwwRootPath, "uploads/exams"));

                     using (var fileStream = new FileStream(path, FileMode.Create))
                     {
                         await examFile.CopyToAsync(fileStream);
                     }
                     exam.ExamFilePath = fileName;
                }

                _context.Add(exam);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CourseId"] = new SelectList(_context.Courses, "CourseId", "CourseName", exam.CourseId);
            return View(exam);
        }

        // GET: Exams/Download/5
        public async Task<IActionResult> Download(int? id)
        {
            if (id == null) return NotFound();
            var exam = await _context.Exams.FindAsync(id);
            if (exam == null || exam.ExamFilePath == null) return NotFound();

            string path = Path.Combine(_hostEnvironment.WebRootPath, "uploads/exams", exam.ExamFilePath);
            byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(path);
            return File(fileBytes, "application/pdf", exam.ExamFilePath);
        }
    }
}
