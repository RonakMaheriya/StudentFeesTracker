using Application.DTOs;

namespace Web.Models
{
    public class DashboardViewModel
    {
        public decimal TotalCollected { get; set; }
        public decimal TotalDue { get; set; }
        public List<StudentDueDto> Dues { get; set; }
    }
}
