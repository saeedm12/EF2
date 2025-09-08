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
    public class StudentConfig : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> S)
        {
            S.HasKey(S => S.Id);
            S.Property(S => S.Id).UseIdentityColumn(1,1);

            S.HasOne(S=>S.StudiesAtDepartment)
                .WithMany(D=>D.AssignedStudents)
                .HasForeignKey(S=>S.DeptId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
