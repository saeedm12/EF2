using EF2.Contexts;
using EF2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EF2.Data
{
    public class ItiDataSeed
    {
        public static int InitializeData(ItiDbContext context)
        { 
            if(!context.Departments.Any())
            {
                var DeptsData = File.ReadAllText("Files\\departments.json");
                List<Department>? Depts = JsonSerializer.Deserialize<List<Department>>(DeptsData);

                if (Depts.Count > 0)
                {
                    context.Departments.AddRange(Depts);
                    int result = context.SaveChanges();
                    if (result == 0) return 0;
                    else return result;
                }
            }
            return 0;
        }
    }
}
