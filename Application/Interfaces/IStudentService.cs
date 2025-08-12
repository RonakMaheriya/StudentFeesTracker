using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface IStudentService
    {
        Task<StudentDueDto> GetStudentDueByIdAsync(int studentId);
        Task<bool> SubmitPaymentAsync(int studentId, decimal amount, String remarks);

    }
}
