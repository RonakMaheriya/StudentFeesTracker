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
    public class FeeService : IFeeService
    {
        private readonly IApplicationDbContext _context;
        
        public FeeService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> GetTotalFeeCollectedAsync()
        {
            return await _context.Fees.SumAsync(f => f.AmountPaid ?? 0);
        }

        public async Task<decimal> GetTotalDueFeeAsync()
        {
            return await _context.Fees.SumAsync(f => f.DueAmount ?? 0);
        }

        public async Task<List<StudentDueDto>> GetStudentsWithDueAsync()
        {
            var a = _context.Students;
            var b = _context.Fees;
            var data = await _context.Students
            .Select(s => new StudentDueDto
            {
                StudentId = s.StudentId,
                StudentName = s.FullName,
                TotalPaid = s.Fees.Sum(f => f.AmountPaid ?? 0 ),
                TotalDue = s.Fees.Sum(f => f.DueAmount ?? 0 ),
                PendingDue = s.Fees.Sum(f => f.DueAmount ?? 0) - s.Fees.Sum(f => f.AmountPaid ?? 0 )
            })
            .Where(x => x.PendingDue > 0)
            .ToListAsync();
           
                    return data;
           
           
           
                }
         }

}
