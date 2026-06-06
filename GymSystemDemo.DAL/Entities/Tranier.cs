using GymSystemDemo.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDemo.DAL.Entities
{
    public class Tranier:GymUser
    {
        public Specialist Specialist { get; set; }
        public DateTime HireDate { get; set; }
        public ICollection<Session> Sessions { get; set; }=new HashSet<Session>();
        

    }
}
