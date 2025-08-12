using System.ComponentModel.DataAnnotations;

namespace Web.Models
{
    public class FeeEditViewModel
    {
        public int FeeId { get; set; }

        [Display(Name = "Student Name")]
        public string StudentName { get; set; }

        public int StudentId { get; set; }

        [Display(Name = "Amount Paid")]
        [Range(0, double.MaxValue)]
        public decimal? AmountPaid { get; set; }

        [Display(Name = "Due Amount")]
        [Range(0, double.MaxValue)]
        public decimal? DueAmount { get; set; }

        [Display(Name = "Payment Date")]
        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public string Remarks { get; set; }
    }

}
