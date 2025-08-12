using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface IFeeService
    {
        Task<decimal> GetTotalFeeCollectedAsync();
        Task<decimal> GetTotalDueFeeAsync();
        Task<List<StudentDueDto>> GetStudentsWithDueAsync();
    }

}
