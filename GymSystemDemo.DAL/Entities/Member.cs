using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDemo.DAL.Entities
{
    public class Member:GymUser
    {
        public string Photo { get; set; } = null!;

        public HealthyRecord HealthyRecord { get; set; } = null!;

        public ICollection<Membership> Membership { get; set; } = new HashSet<Membership>();
   
    public ICollection<Booking> Bookings { get; set;} = new HashSet<Booking>();
    }
}
