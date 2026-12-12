using Medimind.Domain.Entities;
using Medimind.Domain.Enums;
using Medimind.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medimind.Infrastructure.Persistence
{
    public class MedimindDbContext  : IdentityDbContext<ApplicationUser>
    {
        public MedimindDbContext(DbContextOptions<MedimindDbContext> options)
            : base(options){}

        public DbSet<Governorate> Governorates => Set<Governorate>();
        public DbSet<City> Cities => Set<City>();
        public DbSet<Specialty> Specialties => Set<Specialty>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<ReceptionistProfile> ReceptionistProfiles => Set<ReceptionistProfile>();
        public DbSet<Clinic> Clinics => Set<Clinic>();
        public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();
        public DbSet<ScheduleException> ScheduleExceptions => Set<ScheduleException>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Prescription> Prescriptions => Set<Prescription>();
        public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Answer> Answers => Set<Answer>();
        public DbSet<AiConversation> AiConversations => Set<AiConversation>();
        public DbSet<AiMessage> AiMessages => Set<AiMessage>();
        public DbSet<Notification> Notifications => Set<Notification>();


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); 
            builder.ApplyConfigurationsFromAssembly(typeof(MedimindDbContext).Assembly);
        }


        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<Gender>().HaveConversion<byte>();
            configurationBuilder.Properties<VerificationStatus>().HaveConversion<byte>();
            configurationBuilder.Properties<AppointmentStatus>().HaveConversion<byte>();
            configurationBuilder.Properties<QuestionStatus>().HaveConversion<byte>();
            configurationBuilder.Properties<MessageSender>().HaveConversion<byte>();
            configurationBuilder.Properties<NotificationType>().HaveConversion<byte>();
            configurationBuilder.Properties<DayOfWeek>().HaveConversion<byte>();

            configurationBuilder.Properties<DateTime>().HaveColumnType("datetime2(0)");
            configurationBuilder.Properties<TimeOnly>().HaveColumnType("time(0)");
        }
    }
}
