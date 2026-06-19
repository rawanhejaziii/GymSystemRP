using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Entities
{
    public class Plan :BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Membership> Memberships = new HashSet<Membership>();

    }
}
