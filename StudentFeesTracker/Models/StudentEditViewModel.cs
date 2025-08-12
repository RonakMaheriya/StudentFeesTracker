namespace Web.Models
{
    public class StudentEditViewModel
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
        public bool IsActive { get; set; }

        public string ExistingProfilePhotoPath { get; set; }
        public string ExistingIdProofPath { get; set; }

        public IFormFile ProfilePhoto { get; set; }
        public IFormFile IdProof { get; set; }
    }

}
