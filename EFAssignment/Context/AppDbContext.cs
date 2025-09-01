using EFAssignment.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFAssignment.Context
{
    internal class AppDbContext : DbContext
    {

        public AppDbContext() : base()
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=APP01;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        public DbSet<Student> students { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<Instructors> instructors { get; set; }
        public DbSet<Course> courses { get; set; }
        public DbSet<Topics> topics { get; set; }
        public DbSet<Student_Course> Stud_Courses { get; set; }
        public DbSet<Course_Ins> Course_Insts { get; set; }



    }
}
