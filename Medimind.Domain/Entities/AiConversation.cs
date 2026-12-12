using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medimind.Domain.Entities
{
    public class AiConversation
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<AiMessage> Messages { get; set; } = new List<AiMessage>();
    }
}
