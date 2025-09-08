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
    public class DepartmentConfig : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> D)
        {
            D.Property(D => D.Id)
                  .UseIdentityColumn(10, 10);

            D.HasOne(D => D.Manager)
                .WithOne(D => D.ManagedDepartment)
                .HasForeignKey<Department>(D => D.ManagerId);

        }
    }
}
