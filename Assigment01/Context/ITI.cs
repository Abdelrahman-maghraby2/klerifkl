using Assigment01.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Assigment01.Context
{
    internal class ITI : DbContext
    {
        public ITI() :base()
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>()
                        .HasOne(c => c.Crs_ins)
                        .WithMany();

            modelBuilder.Entity<Instractor>()
                        .HasMany(i => i.crs_ins)
                        .WithOne(c => c.Ins)
                        .HasForeignKey(c => c.Ins_ID);

            modelBuilder.Entity<Student>()
                        .HasOne(s => s.Dept)
                        .WithMany(d => d.Students)
                        .HasForeignKey(s => s.DeptID);  
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=ITIDb;Trusted_connection=True;TrustServerCertificate=true");
        }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Course_Instractor> Course_Instractors { get; set; }
        public DbSet<Instractor> Instractors { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<StudentCourse> Students_Courses { get; set; }
        public DbSet<Student> Students { get; set; }

    }
}
