using System.ComponentModel.DataAnnotations;

namespace Web.Models
{
    public class FeeViewModel
    {
        public int StudentId { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal? AmountPaid { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal? DueAmount { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public string Remarks { get; set; }

        public string StudentName { get; set; } // Optional, for display
    }

}
