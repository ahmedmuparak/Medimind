using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medimind.Domain.Entities
{
    public class ScheduleException
    {
        public int Id { get; set; }
        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = null!;
        public DateOnly ExceptionDate { get; set; }
        public string? Reason { get; set; }
    }
}
