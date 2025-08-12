using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Class { get; set; }
        public string Batch { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime JoiningDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public string ProfilePhotoPath { get; set; }
        public string IdProofPath { get; set; }

        public ICollection<Fee> Fees { get; set; }
        public ICollection<Attendance> Attendances { get; set; }
    }

}
