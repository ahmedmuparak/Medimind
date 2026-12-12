using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Medimind.Domain.Enums;


namespace Medimind.Domain.Entities
{
    public class Question
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;
        public int SpecialtyId { get; set; }
        public Specialty Specialty { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string Body { get; set; } = null!;
        public bool IsAnonymous { get; set; }
        public QuestionStatus Status { get; set; } = QuestionStatus.Open;
        public DateTime CreatedAt { get; set; }

        public ICollection<Answer> Answers { get; set; } = new List<Answer>();
    }
}
