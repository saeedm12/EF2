using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF2.Models
{
    [Table("Department")]
    public class Department
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        public DateTime HiringDate { get; set; }

        [InverseProperty(nameof(Instructor.ManagedDepartment))]
        public virtual Instructor Manager { get; set; } // Navigation Prop to -> ManagedDept

        [ForeignKey(nameof(Manager))]
        public int ManagerId { get; set; }

        [InverseProperty(nameof(Instructor.WorksAtDepartment))]
        public virtual ICollection<Instructor> AssignedInstructors { get; set; } = new HashSet<Instructor>();

        [InverseProperty(nameof (Student.StudiesAtDepartment))]
        public virtual ICollection<Student> AssignedStudents { get; set; } = new HashSet<Student>();

    }
}
