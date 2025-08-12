using Domain.Entities;
using System;
using Microsoft.AspNetCore.Mvc;
using Web.Models;
using Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace Web.Controllers
{
    //[Route("[controller]/[action]")]
    public class FeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        //[HttpGet("Fee/Create/{studentId}")]
         [HttpGet]
         public async Task<IActionResult> Create(int studentId)
         {
             var student = await _context.Students.FindAsync(studentId);
             if (student == null)
             {
                 return NotFound();
             }
        
             var model = new FeeCreateViewModel
             {
                 StudentId = studentId,
                 StudentName = student.FullName // or FirstName + " " + LastName if you split it
             };
        
             return View(model);
         }


    //    [HttpGet]
    //    public async Task<IActionResult> Create(int studentId)
    //    {
    //        var student = await _context.Students.FindAsync(studentId);
    //        if (student == null)
    //            return NotFound();
    //
    //        var existingFee = await _context.Fees.FirstOrDefaultAsync(f => f.StudentId == studentId);
    //
    //        var model = new FeeViewModel
    //        {
    //            StudentId = studentId,
    //            StudentName = student.FullName,
    //            AmountPaid = existingFee?.AmountPaid,
    //            DueAmount = existingFee?.DueAmount,
    //            PaymentDate = existingFee?.PaymentDate ?? DateTime.Now,
    //            Remarks = existingFee?.Remarks ?? ""
    //        };
    //
    //        return View("CreateOrUpdate", model);
    //    }


        
    //    [HttpPost]
    //    public async Task<IActionResult> Create(FeeCreateViewModel model)
    //    {
    //        if (ModelState.IsValid)
    //        {
    //            var fee = new Fee
    //            {
    //                StudentId = model.StudentId,
    //                AmountPaid = model.AmountPaid,
    //                DueAmount = model.DueAmount,
    //                PaymentDate = model.PaymentDate,
    //                Remarks = model.Remarks ?? ""
    //            };
    //
    //            _context.Fees.Add(fee);
    //            await _context.SaveChangesAsync();
    //
    //            return RedirectToAction("Index", "Student");
    //        }
    //
    //        return View(model);
    //    }

        [HttpPost]
        public async Task<IActionResult> Create(FeeCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check if fee already exists for this student
            var existingFee = await _context.Fees
                .FirstOrDefaultAsync(f => f.StudentId == model.StudentId);

            if (existingFee != null)
            {
                // Fee already exists — show message
                TempData["ErrorMessage"] = "Fee record already exists for this student. Please click 'Edit' to update it.";
                return RedirectToAction("Index", "Student");
            }

            // No existing fee — proceed to add
            var fee = new Fee
            {
                StudentId = model.StudentId,
                AmountPaid = model.AmountPaid,
                DueAmount = model.DueAmount,
                PaymentDate = model.PaymentDate,
                Remarks = model.Remarks ?? ""
            };

            _context.Fees.Add(fee);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Fee added successfully.";
            return RedirectToAction("Index", "Student");
        }



        // GET: Fee/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int StudentId)
        {
            var fee = await _context.Fees
                .Include(f => f.Student)
                .FirstOrDefaultAsync(f => f.StudentId == StudentId);

            if (fee == null)
                return NotFound();

            var model = new FeeEditViewModel
            {
                FeeId = fee.FeeId,
                StudentId = fee.StudentId,
                StudentName = fee.Student.FullName,
                AmountPaid = fee.AmountPaid,
                DueAmount = fee.DueAmount,
                PaymentDate = fee.PaymentDate,
                Remarks = fee.Remarks
            };

            return View(model);
        }

        // POST: Fee/Edit/5
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(FeeEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var fee = await _context.Fees.FindAsync(model.FeeId);
            if (fee == null)
                return NotFound();

            fee.AmountPaid = model.AmountPaid;
            fee.DueAmount = model.DueAmount;
            fee.PaymentDate = model.PaymentDate;
            fee.Remarks = model.Remarks;
            

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Student");
        }

        [HttpPost]
       // [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrUpdate(FeeViewModel model)
        {
            if (!ModelState.IsValid)
                return View("Create", model); // or redirect to form again

            // Try to find existing fee for the same student
            var existingFee = await _context.Fees
                .FirstOrDefaultAsync(f => f.StudentId == model.StudentId);

            if (existingFee != null)
            {
                // Update existing record
                existingFee.AmountPaid = model.AmountPaid;
                existingFee.DueAmount = model.DueAmount;
                existingFee.PaymentDate = model.PaymentDate;
                existingFee.Remarks = model.Remarks;
            }
            else
            {
                // Add new fee
                var newFee = new Fee
                {
                    StudentId = model.StudentId,
                    AmountPaid = model.AmountPaid,
                    DueAmount = model.DueAmount,
                    PaymentDate = model.PaymentDate,
                    Remarks = model.Remarks
                };

                _context.Fees.Add(newFee);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Student");
        }


    }

}
