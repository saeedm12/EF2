using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF2.Models
{
    public class Topic
    {
        public int Id { get; set; }
        public string Name { get; set; }


        [InverseProperty(nameof(Course.CourseTopics))]
        public virtual ICollection<Course> AssignedTopics { get; set; } = new HashSet<Course>();


    }
}
