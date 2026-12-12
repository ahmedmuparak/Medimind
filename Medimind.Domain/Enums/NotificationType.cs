using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medimind.Domain.Enums
{
    public enum NotificationType
    {
        AppointmentBooked = 0,
        AppointmentConfirmed = 1,
        AppointmentCancelled = 2,
        AppointmentReminder = 3,
        PrescriptionIssued = 4,
        QuestionAnswered = 5,
        DoctorVerified = 6,
        DoctorRejected = 7
    }
}
