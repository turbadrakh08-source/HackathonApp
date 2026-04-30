using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackathonData.Models
{
    public sealed class HackathonResults
    {
        [Key]
        [Range(1, int.MaxValue, ErrorMessage = "Id must be greater than 0")]
        public int ID { get; set; }
        
        [Required, MaxLength(100)]
        public string TeamName { get; set; } = string.Empty;
        
        [Required, MaxLength(100)]
        public string ProjectName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required]
        public DateTime EventDate { get; set; }

        [Range(0.0,100.0)]
        public decimal Score { get; set; }

        [Range(1, 15)]
        public int Members { get; set; }

        [Required, MaxLength(100)]
        public string Captain { get; set; }= string.Empty;
    }
}
