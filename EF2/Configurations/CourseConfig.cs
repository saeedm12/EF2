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
    public class CourseConfig : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> C)
        {
           C.HasOne(C=>C.CourseTopics)
                .WithMany(T=>T.AssignedTopics)
                .HasForeignKey(C=>C.TopicId)
                .OnDelete(DeleteBehavior.NoAction);
              
        }
    }
}
