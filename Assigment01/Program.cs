using Assigment01.Context;
using Assigment01.Models;
using Microsoft.EntityFrameworkCore;

namespace Assigment01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ITI iti = new ITI();
            #region insert

            //var student01 = new Student
            //{
            //    FName = "Omar",
            //    LName = "Hassan",
            //    Age = 21,
            //    Address = "Cairo",
            //    DeptID = 1
            //};
            //iti.Students.Add(student01);
            //iti.SaveChanges();
            //Console.WriteLine("/////////////////////");
            //var student02 = new Student
            //{
            //    FName = "ahmed",
            //    LName = "mohsen",
            //    Age = 55,
            //    Address = "Cairo",
            //    DeptID = 2
            //};
            //iti.Students.Add(student02);
            //iti.SaveChanges();
            //Console.WriteLine("/////////////////////");

            //var student = new Student
            //{
            //    FName = "mostafa",
            //    LName = "heseen",
            //    Age = 51,
            //    Address = "shiben",
            //    DeptID = 1
            //};
            //iti.Students.Add(student);
            //iti.SaveChanges();
            #endregion

            #region select
            //var students = iti.Students.ToList();

            //var student101 = iti.Students.Find(1);

            //var olderStudents = iti.Students
            //                           .Where(s => s.Age > 20)
            //                           .ToList();
            #endregion

            #region update
            //var student01 = iti.Students.Find(1);
            //if (student01 != null)
            //{
            //    student01.Age = 22;
            //    student01.Address = "shbeen elkom";
            //    iti.SaveChanges();
            //} 
            #endregion

            #region remove
            //var student = iti.Students.Find(1);
            //if (student != null)
            //{
            //    iti.Students.Remove(student);
            //   iti.SaveChanges();
            //}

            #endregion
            #region lazy
            //var student = iti.Students.FirstOrDefault(s => s.StudentId == 1);

            //var courses = student?.StudentCourses.ToList();
            #endregion
            #region Egare
            //var student = iti.Students
            //             .Include(s => s.StudentCourses)
            //             .FirstOrDefault(s => s.StudentId == 1);

            //var courses = student.StudentCourses.ToList();
            #endregion

        }


    }
    
}
