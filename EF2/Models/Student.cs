using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF2.Models
{
    [Table("Students")]
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }

        [InverseProperty(nameof(Department.AssignedStudents))]
        public virtual Department StudiesAtDepartment { get; set; }

        [ForeignKey(nameof(StudiesAtDepartment))]
        public int DeptId { get; set; }

        public virtual ICollection<StudentCourse> Courses { get; set; } = new HashSet<StudentCourse>();

    }
}
