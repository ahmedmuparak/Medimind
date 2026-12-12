using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Medimind.Domain.Enums;

namespace Medimind.Domain.Entities
{
    public class Doctor
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public int SpecialtyId { get; set; }
        public Specialty Specialty { get; set; } = null!;
        public string LicenseNumber { get; set; } = null!;
        public string? Bio { get; set; }
        public byte YearsOfExperience { get; set; }
        public string? PhotoUrl { get; set; }
        public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;
        public DateTime? VerifiedAt { get; set; }
        public string? VerifiedByUserId { get; set; }
        public ReceptionistProfile? ReceptionistProfile { get; set; }
        public Clinic? Clinic { get; set; }
        public ICollection<Answer> Answers { get; set; } = new List<Answer>();
    }
}
