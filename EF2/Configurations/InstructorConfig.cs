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
    public class InstructorConfig : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> ins)
        {
            ins.HasKey(ins => ins.Id);
            ins.Property(ins => ins.Id).UseIdentityColumn(1,1);
            ins.Property(ins => ins.DeptId).HasColumnName("DeptId");

            ins.HasOne(ins=>ins.WorksAtDepartment)
                .WithMany(D=>D.AssignedInstructors)
                .HasForeignKey(ins=>ins.DeptId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
