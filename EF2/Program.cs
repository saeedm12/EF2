using EF2.Contexts;
using EF2.Data;
using EF2.Models;
using Microsoft.EntityFrameworkCore;

namespace EF2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ItiDbContext ItiContext = new ItiDbContext();



            //Instructor Manager = new Instructor()
            //{
            //    Name = "Saeed",
            //    Salary = 10000,
            //    Bonus = 50,
            //    Address = "Cairo",
            //    Hours_Rate = 50,

            //};


            //Department department = new Department()
            //{
            //    Name = "IT",
            //    HiringDate = DateTime.Now,
            //    ManagerId = 1
            //};

            //Student student1 = new Student()
            //{
            //    Name = "Soso",
            //    Address="Cairo",
            //    Age=21,
            //    DeptId=10,
            //};
            //Student student2 = new Student()
            //{
            //    Name = "Yudaz",
            //    Address = "Cairo",
            //    Age = 21,
            //    DeptId = 10,
            //};

            //Console.WriteLine(ItiContext.Entry<Student>(student2).State);
            //ItiContext.Add(student2);
            //Console.WriteLine(ItiContext.Entry<Student>(student2).State);

            //ItiContext.SaveChanges();




            //Console.WriteLine(ItiContext.Entry<Department>(department).State);
            //ItiContext.Add(department);
            //Console.WriteLine(ItiContext.Entry<Department>(department).State);

            //ItiContext.SaveChanges();





            //Console.WriteLine(ItiContext.Entry<Instructor>(Manager).State);
            //ItiContext.Add(Manager);
            //Console.WriteLine(ItiContext.Entry<Instructor>(Manager).State);

            //ItiContext.SaveChanges();

            //var Instructor = ItiContext.instructors.FirstOrDefault(ins => ins.Id == 1);
            //Instructor.DeptId = 10;
            //Console.WriteLine(ItiContext.Entry<Instructor>(Instructor).State);

            //ItiContext.SaveChanges();

            //ItiContext.Remove(Instructor);
            //Console.WriteLine(ItiContext.Entry<Instructor>(Instructor).State);

            //ItiContext.SaveChanges();






            //int result = ItiDataSeed.InitializeData(ItiContext);
            //if (result == 0) Console.WriteLine("Something went wrong");
            //else Console.WriteLine("Added Successfully");

            //Eager Loading 

            //var Dept = ItiContext.Departments.Include(e => e.Manager).FirstOrDefault(D => D.Id == 10);
            //Console.WriteLine(Dept?.Manager?.Name ?? "N/A");

            //Lazy Loading 

            var Dept = ItiContext.Departments.FirstOrDefault(i => i.Id == 10);
            foreach (var Student in Dept.AssignedStudents)
            {
                Console.WriteLine(Student.Name);
            }





        }
    }
}
