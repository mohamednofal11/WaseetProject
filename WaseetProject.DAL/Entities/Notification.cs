using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace WaseetProject.DAL.Entities
{
   
    public class Notification : BaseEntity
    {
        
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [Required, MaxLength(50)]
        public string Type { get; set; } = null!;

        [Required, MaxLength(200)]
        public string Title { get; set; } = null!;

        [MaxLength(1000)]
        public string? Body { get; set; }

        [MaxLength(500)]
        public string? TargetUrl { get; set; }

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}