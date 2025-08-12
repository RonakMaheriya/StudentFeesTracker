namespace Web.Models
{
    public class StudentDueDtoViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalDue { get; set; }
        public decimal PendingDue { get; set; }
    }
}
