using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Medimind.Domain.Enums;


namespace Medimind.Domain.Entities
{
    public class AiMessage
    {
        public int Id { get; set; }
        public int ConversationId { get; set; }
        public AiConversation Conversation { get; set; } = null!;
        public MessageSender Sender { get; set; }
        public string Content { get; set; } = null!;
        public int? SuggestedSpecialtyId { get; set; }
        public Specialty? SuggestedSpecialty { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
