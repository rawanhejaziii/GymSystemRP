using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Entities
{
    public class Member :BaseEntity
    {
        public string Photo { get; set; } = null!;
        public DateTime JoinDate { get; set; }
        public HealthRecord HealthRecord { get; set; } = null!;
        public ICollection<Membership> Memberships = new HashSet<Membership>();
        public ICollection<Booking> Bookings { get; set; } = new HashSet<Booking>();

    }
}
