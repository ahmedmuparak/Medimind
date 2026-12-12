using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medimind.Domain.Entities
{
    public class Clinic
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int CityId { get; set; }
        public City City { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? Phone { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;
        public decimal ConsultationFee { get; set; }
        public byte SlotDurationMinutes { get; set; } = 30;

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }

        public ICollection<DoctorSchedule> Schedules { get; set; } = new List<DoctorSchedule>();
        public ICollection<ScheduleException> Exceptions { get; set; } = new List<ScheduleException>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
