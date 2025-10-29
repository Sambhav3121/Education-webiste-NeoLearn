using System;
using System.ComponentModel.DataAnnotations;

namespace Neo.Models
{
    public class Certificate
    {
        [Key]
        public int CertificateId { get; set; }

        [Required]
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public string CertificateCode { get; set; }

        public Guid UserId { get; set; }   
        public User User { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }
    }
}
