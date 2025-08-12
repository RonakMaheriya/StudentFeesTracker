using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Fee
    {
        public int FeeId { get; set; }
        public int StudentId { get; set; }
        public decimal? AmountPaid { get; set; } 
        public decimal? DueAmount { get; set; } 
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string Remarks { get; set; } = "";

        public Student Student { get; set; }
    }

}
