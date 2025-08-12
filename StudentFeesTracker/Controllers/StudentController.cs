using System.Text;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web.Models;

namespace Web.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly IApplicationDbContext _context;

        public StudentController(IStudentService studentService, IApplicationDbContext context  )
        {
            _studentService = studentService;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var students = await _context.Students.ToListAsync();
            return View(students);
        }

        // GET: Student/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Register(StudentRegistrationViewModel model)
        {
            if (ModelState.IsValid)
            {
                var student = new Student
                {
                    FullName = model.FullName,
                    Gender = model.Gender,
                    DateOfBirth = model.DateOfBirth,
                    Class = model.Class,
                    Batch = model.Batch,
                    ContactNumber = model.ContactNumber,
                    Email = model.Email,
                    Address = model.Address
                };

                // File upload logic
                if (model.ProfilePhoto != null)
                {
                    var profilePath = Path.Combine("wwwroot/uploads/photos", Guid.NewGuid() + Path.GetExtension(model.ProfilePhoto.FileName));
                    using (var stream = new FileStream(profilePath, FileMode.Create))
                    {
                        await model.ProfilePhoto.CopyToAsync(stream);
                    }
                    student.ProfilePhotoPath = "/uploads/photos/" + Path.GetFileName(profilePath);
                }

                if (model.IdProof != null)
                {
                    var idPath = Path.Combine("wwwroot/uploads/idproofs", Guid.NewGuid() + Path.GetExtension(model.IdProof.FileName));
                    using (var stream = new FileStream(idPath, FileMode.Create))
                    {
                        await model.IdProof.CopyToAsync(stream);
                    }
                    student.IdProofPath = "/uploads/idproofs/" + Path.GetFileName(idPath);
                }

                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index"); // or confirmation page
            }

            return View(model);
        }


        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            var model = new StudentEditViewModel
            {
                StudentId = student.StudentId,
                FullName = student.FullName,
                Gender = student.Gender,
                DateOfBirth = student.DateOfBirth,
                Class = student.Class,
                Batch = student.Batch,
                ContactNumber = student.ContactNumber,
                Email = student.Email,
                Address = student.Address,
                IsActive = student.IsActive,
                ExistingProfilePhotoPath = student.ProfilePhotoPath,
                ExistingIdProofPath = student.IdProofPath
            };

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(StudentEditViewModel model)
        {
           // if (!ModelState.IsValid)
             //   return View(model);

            var student = await _context.Students.FindAsync(model.StudentId);
            if (student == null) return NotFound();

            student.FullName = model.FullName;
            student.Gender = model.Gender;
            student.DateOfBirth = model.DateOfBirth;
            student.Class = model.Class;
            student.Batch = model.Batch;
            student.ContactNumber = model.ContactNumber;
            student.Email = model.Email;
            student.Address = model.Address;
            student.IsActive = model.IsActive;

            // Handle Profile Photo
            if (model.ProfilePhoto != null)
            {
                var profilePath = Path.Combine("wwwroot/uploads/photos", Guid.NewGuid() + Path.GetExtension(model.ProfilePhoto.FileName));
                using (var stream = new FileStream(profilePath, FileMode.Create))
                {
                    await model.ProfilePhoto.CopyToAsync(stream);
                }
                student.ProfilePhotoPath = "/uploads/photos/" + Path.GetFileName(profilePath);
            }

            // Handle ID Proof
            if (model.IdProof != null)
            {
                var idPath = Path.Combine("wwwroot/uploads/idproofs", Guid.NewGuid() + Path.GetExtension(model.IdProof.FileName));
                using (var stream = new FileStream(idPath, FileMode.Create))
                {
                    await model.IdProof.CopyToAsync(stream);
                }
                student.IdProofPath = "/uploads/idproofs/" + Path.GetFileName(idPath);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }



        // Export to CSV
        public async Task<IActionResult> ExportToCsv()
        {
            var students = await _context.Students.ToListAsync();
            var builder = new StringBuilder();
            builder.AppendLine("Id,FullName,Gender,DOB,Class,Batch,Contact,Email,Address");

            foreach (var s in students)
            {
                builder.AppendLine($"{s.StudentId},{s.FullName},{s.Gender},{s.DateOfBirth?.ToString("yyyy-MM-dd")},{s.Class},{s.Batch},{s.ContactNumber},{s.Email},{s.Address}");
            }

            return File(Encoding.UTF8.GetBytes(builder.ToString()), "text/csv", "Students.csv");
        }
        public async Task<IActionResult> EditDue(int id)
        {
            var student = await _studentService.GetStudentDueByIdAsync(id);

            if (student == null)
                return NotFound();

            return View(student); // This view will show the form
        }

        [HttpPost]
        public async Task<IActionResult> EditDue(int studentId, decimal paymentAmount, string Remarks)
        {
            var result = await _studentService.SubmitPaymentAsync(studentId, paymentAmount, Remarks);

            if (!result)
            {
                ModelState.AddModelError("", "Failed to update payment.");
                return RedirectToAction("EditDue", new { id = studentId });
            }

            return RedirectToAction("Index", "Dashboard");
        }


    }
}
