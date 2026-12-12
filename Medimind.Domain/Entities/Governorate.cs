using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medimind.Domain.Entities
{
    public class Governorate
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<City> Cities { get; set; } = new List<City>();
    }
}
