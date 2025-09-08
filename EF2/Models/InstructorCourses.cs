using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF2.Models
{
    public class InstructorCourses
    {
        public virtual Instructor Instructor { get; set; }
        public virtual Course Course { get; set; }

        [ForeignKey(nameof(Instructor))]    
        public int InstructorId { get; set; }
        [ForeignKey(nameof(Course))]
        public int CourseId { get; set; }

        public string evaluate{ get; set; }

    }
}
