using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IApplicationDbContext _context;
        public StudentService(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<StudentDueDto> GetStudentDueByIdAsync(int studentId)
        {
            var student = await _context.Students
                .Include(s => s.Fees)
                .FirstOrDefaultAsync(s => s.StudentId == studentId);

            if (student == null) return null;

            return new StudentDueDto
            {
                StudentId = student.StudentId,
                StudentName = student.FullName,
                TotalPaid = student.Fees.Sum(f => (decimal?)f.AmountPaid) ?? 0,
                TotalDue = student.Fees.Sum(f => (decimal?)f.DueAmount) ?? 0,
                PendingDue = student.Fees.Sum(f =>
                    ((decimal?)f.DueAmount ?? 0) - ((decimal?)f.AmountPaid ?? 0))
            };
        }


        public async Task<bool> SubmitPaymentAsync(int studentId, decimal amount, string remarks)
        {
            var fee1 = await _context.Fees.ToListAsync();


            var fee = await _context.Fees
                .Where(f => f.StudentId == studentId &&
                    ((decimal?)f.DueAmount ?? 0) > ((decimal?)f.AmountPaid ?? 0))
                .OrderBy(f => f.FeeId)
                .FirstOrDefaultAsync();

            if (fee == null) return false;

            fee.AmountPaid = (fee.AmountPaid ?? 0) + amount;
            fee.Remarks = remarks;

            await _context.SaveChangesAsync();
            return true;
        }


    }
}
