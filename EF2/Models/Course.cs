using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF2.Models
{
    [Table("Course")]

    public class Course
    {
        public int Id { get; set; }
        public int Duration { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public virtual ICollection<StudentCourse> Students { get; set; } = new HashSet<StudentCourse>();

        public virtual ICollection<InstructorCourses> Instructors { get; set;} = new HashSet<InstructorCourses>();

        [InverseProperty(nameof(Topic.AssignedTopics))]
        public virtual Topic CourseTopics { get; set; }



        [ForeignKey(nameof(CourseTopics))]
        public int TopicId { get; set; }    

    }
}
