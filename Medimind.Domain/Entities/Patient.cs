using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Medimind.Domain.Enums;


namespace Medimind.Domain.Entities
{
    public class Patient
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public DateOnly? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
        public int? CityId { get; set; }
        public City? City { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Question> Questions { get; set; } = new List<Question>();
    }
}
