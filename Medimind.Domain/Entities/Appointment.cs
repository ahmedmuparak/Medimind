using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Medimind.Domain.Enums;

namespace Medimind.Domain.Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;
        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = null!;
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
        public string? Reason { get; set; }
        public decimal FeeAtBooking { get; set; }
        public string? CancelledByUserId { get; set; }
        public DateTime? CancelledAt { get; set; }
        public string? CancellationReason { get; set; }
        public string CreatedByUserId { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public byte[] RowVersion { get; set; } = null!;
        public Prescription? Prescription { get; set; }
    }
}
