using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymSystem.DAL.Entities
{
    public class HealthRecord :BaseEntity
    {
        public decimal Height { get; set; }
        public decimal Width { get; set; }
        [Required, MaxLength(50)]
        public string BloodType { get; set; } = null!;
        [MaxLength(100)]
        public string? Note { get; set; }
        public Member Member { get; set; } = null!;
        public int MemberId { get; set; }

    }
}
