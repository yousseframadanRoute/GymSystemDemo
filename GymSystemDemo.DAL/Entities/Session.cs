using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDemo.DAL.Entities
{
    public class Session:BaseEntity
    {

        public string Description { get; set; } = null!;

        public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
        public Tranier Tranier { get; set; } = null!;
        public int TranierId { get; set; }

        public Category Category { get; set; } = null!;
        public int CategoryId { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new HashSet<Booking>();


    }

}
