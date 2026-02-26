using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CodeFirstApproach.Models
{
    public class Student
    {
        public Student()
        {
            this.Enrollments = new HashSet<Enrollment>();
        }

        [Key]
        public int StudentId { get; set; }

        [Required]
        //[StringLength(50, MinimumLength = 2)]
        public string Name { get; set; }

        [Range(18, 100)]
        public int Age { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public virtual ICollection<Enrollment> Enrollments { get; set; }
    }
}