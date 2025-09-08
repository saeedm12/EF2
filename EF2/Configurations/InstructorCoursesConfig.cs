using EF2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF2.Configurations
{
    public class InstructorCoursesConfig : IEntityTypeConfiguration<InstructorCourses>
    {
        public void Configure(EntityTypeBuilder<InstructorCourses> IC)
        {
            IC.HasKey(IC=> new {IC.InstructorId,IC.CourseId});
        }
    }
}
