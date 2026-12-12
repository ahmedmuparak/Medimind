using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medimind.Domain.Entities
{
    public class City
    {
        public int Id { get; set; }
        public int GovernorateId { get; set; }
        public Governorate Governorate { get; set; } = null!;
        public string Name { get; set; } = null!;
    }
}
